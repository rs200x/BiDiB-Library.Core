using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Models.Messages.Input;
using org.bidib.Net.Core.Models.Messages.Output;
using org.bidib.Net.Core.Services.Interfaces;
using org.bidib.Net.Core.Services.Logging;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Message;

/// <summary>
/// The message service is the main instance processing incoming and outgoing bidib messages
/// Incoming messages get transformed into <see cref="BiDiBInputMessage"/> and provided to all <see cref="IMessageReceiver"/>
/// Outgoing messages get queued and send to the interface
/// </summary>
[Localizable(false)]
[Export(typeof(IBiDiBMessageService))]
[PartCreationPolicy(CreationPolicy.Shared)]
public sealed class BiDiBMessageService : IBiDiBMessageService
{
    private readonly IConnectionService connectionService;
    private readonly IBiDiBMessageExtractor messageExtractor;
    private readonly IDataMessageLogger dataMessageLogger;
    private readonly ILogger<BiDiBMessageService> logger;
    private readonly BlockingCollection<BiDiBInputMessage> messageQueue;
    private readonly BlockingCollection<BiDiBOutputMessage> outputMessageQueue;
    private readonly ConcurrentDictionary<int, byte> addressSequenceNumbers;
    private readonly ConcurrentDictionary<int, IMessageReceiver> messageReceivers;
    private static readonly byte[] DefaultInterfaceAddress = [0];
    private CancellationTokenSource cancellationTokenSource;
    private Task inputQueueTask;
    private Task outputQueueTask;
    private readonly Stopwatch inputProcessWatch;

    // Optimization: cached receiver snapshot to avoid allocating list on every message
    private volatile IMessageReceiver[] cachedReceivers = [];
    private int receiversVersion;

    // Configuration for high-throughput scenarios
    private const int MaxParallelReceivers = 8; // Limit parallel execution per message
    private const int MessageBatchSize = 10; // Process multiple messages in batch when queue is full

    [ImportingConstructor]
    public BiDiBMessageService(
        IConnectionService connectionService,
        IBiDiBMessageExtractor messageExtractor,
        IDataMessageLogger dataMessageLogger,
        ILoggerFactory loggerFactory)
    {
        logger = loggerFactory.CreateLogger<BiDiBMessageService>();

        this.connectionService = connectionService;
        this.connectionService.DataReceived += ProcessMessage;
        this.messageExtractor = messageExtractor;
        this.dataMessageLogger = dataMessageLogger;

        messageQueue = new BlockingCollection<BiDiBInputMessage>(new ConcurrentQueue<BiDiBInputMessage>());
        outputMessageQueue = new BlockingCollection<BiDiBOutputMessage>(new ConcurrentQueue<BiDiBOutputMessage>());

        addressSequenceNumbers = new ConcurrentDictionary<int, byte>();
        messageReceivers = new ConcurrentDictionary<int, IMessageReceiver>();

        inputProcessWatch = new Stopwatch();
    }

    public bool IsActive { get; internal set; }

    public void Activate()
    {
        IsActive = true;
        cancellationTokenSource = new CancellationTokenSource();

        // init processing
        inputQueueTask = Task.Factory.StartNew(ProcessQueue, TaskCreationOptions.LongRunning);
        outputQueueTask = Task.Factory.StartNew(ProcessOutputQueue, TaskCreationOptions.LongRunning);
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            return;
        }

        IsActive = false;
        cancellationTokenSource.Cancel();
        Task.WaitAll(inputQueueTask, outputQueueTask);
        ClearQueue();
    }

    public void Cleanup()
    {
        ClearQueue();
        addressSequenceNumbers.Clear();
    }

    #region handle incoming messages

    public void ProcessMessage(byte[] messageBytes)
    {
        try
        {
            var inputMessages = messageExtractor.ExtractMessage(messageBytes, connectionService.MessageSecurity);

            foreach (var inputMessage in inputMessages)
            {
                LogMessageInput(inputMessage);
                messageQueue.Add(inputMessage, cancellationTokenSource.Token);
            }
        }
        catch (Exception e) when (e is ArgumentOutOfRangeException or IndexOutOfRangeException)
        {
            logger.LogError(e, "Message bytes could not be processed {DataString}", messageBytes.GetDataString());
        }
    }

    private void ProcessQueue()
    {
        var messageBatch = new List<BiDiBInputMessage>(MessageBatchSize);

        while (IsActive)
        {
            if (cancellationTokenSource.IsCancellationRequested)
            {
                continue;
            }

            BiDiBInputMessage messageItem;

            try
            {
                if (!messageQueue.TryTake(out messageItem, 20, cancellationTokenSource.Token))
                {
                    continue;
                }
            }
            catch (OperationCanceledException operationCanceled)
            {
                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug(operationCanceled, "Input message queue processing: {Message}", operationCanceled.Message);
                }

                continue;
            }

            // Batch processing: collect multiple messages if queue is under load
            messageBatch.Add(messageItem);
            FillBatch(messageBatch);

            // Process all messages in batch
            foreach (var msg in messageBatch)
            {
                ProcessInputMessage(msg);
            }

            messageBatch.Clear();
        }

        logger.LogDebug("Input message queue processing finished");
    }

    private void FillBatch(List<BiDiBInputMessage> batch)
    {
        while (batch.Count < MessageBatchSize && messageQueue.Count > 0
                                              && messageQueue.TryTake(out var nextMessage, 0,
                                                  cancellationTokenSource.Token))
        {
            batch.Add(nextMessage);
        }
    }

    private void ProcessInputMessage(BiDiBInputMessage messageItem)
    {
        // Use cached receiver snapshot to avoid allocating on every message
        var currentReceivers = cachedReceivers;

        if (currentReceivers.Length == 0)
        {
            return; // No receivers registered
        }

        inputProcessWatch.Restart();

        // Use Parallel.ForEach for better throughput with high-frequency messages
        // This avoids the overhead of Task.WaitAll and allows concurrent processing
        var parallelOptions = new ParallelOptions
        {
            MaxDegreeOfParallelism = MaxParallelReceivers,
            CancellationToken = cancellationTokenSource.Token
        };

        try
        {
            Parallel.ForEach(currentReceivers, parallelOptions,
                receiver => { SendMessageToReceiver(messageItem, receiver); });
        }
        catch (OperationCanceledException)
        {
            // Expected during shutdown
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "Error during parallel message processing for '{Sequence}-{MessageType}'",
                messageItem.SequenceNumber, messageItem.MessageType);
        }

        inputProcessWatch.Stop();

        if (inputProcessWatch.ElapsedMilliseconds > 100)
        {
            logger.LogWarning("Total message processing of '{Sequence}-{MessageType}' took {ElapsedMilliseconds}ms!",
                messageItem.SequenceNumber, messageItem.MessageType, inputProcessWatch.ElapsedMilliseconds);
        }
    }

    private readonly ThreadLocal<Stopwatch> threadLocalStopwatch = new ThreadLocal<Stopwatch>(() => new Stopwatch());

    private void SendMessageToReceiver(BiDiBInputMessage messageItem, IMessageReceiver receiver)
    {
        var receiverWatch = threadLocalStopwatch.Value;
        receiverWatch.Restart();

        try
        {
            receiver.ProcessMessage(messageItem);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Message could not be processed by {ReceiverName}. {MessageItem}",
                receiver.GetType().Name, messageItem);
        }

        receiverWatch.Stop();

        if (receiverWatch.ElapsedMilliseconds > 100)
        {
            logger.LogWarning(
                "Message processing of '{Sequence}-{MessageType}' for {Receiver} took {ElapsedMilliseconds}ms",
                messageItem.SequenceNumber, messageItem.MessageType, receiver.GetType().Name,
                receiverWatch.ElapsedMilliseconds);
        }
    }

    private void ProcessOutputQueue()
    {
        while (IsActive)
        {
            if (cancellationTokenSource.IsCancellationRequested)
            {
                continue;
            }

            BiDiBOutputMessage outputMessageItem;

            try
            {
                outputMessageItem = outputMessageQueue.Take(cancellationTokenSource.Token);
            }
            catch (OperationCanceledException operationCanceled)
            {
                if (logger.IsEnabled(LogLevel.Debug))
                {
                    logger.LogDebug(operationCanceled, "Output message queue processing: {Message}", operationCanceled.Message);
                }

                continue;
            }

            if (outputMessageItem == null || cancellationTokenSource.IsCancellationRequested)
            {
                continue;
            }

            var messageBytes = outputMessageItem is MultiOutputMessage multiMessage
                ? BiDiBMessageGenerator.GenerateMessage(multiMessage.Messages)
                : BiDiBMessageGenerator.GenerateMessage(outputMessageItem);

            var size = GetMessageSize(messageBytes);

            LogMessageOutput(outputMessageItem, messageBytes);
            connectionService.SendData(messageBytes, size);
        }

        logger.LogDebug("Output message queue processing finished");
    }

    private void ClearQueue()
    {
        while (messageQueue.Count > 0)
        {
            messageQueue.TryTake(out _, 10, cancellationTokenSource.Token);
        }

        while (outputMessageQueue.Count > 0)
        {
            outputMessageQueue.TryTake(out _, 10, cancellationTokenSource.Token);
        }
    }

    #endregion

    #region handle outgoing messages

    public void SendMessage(BiDiBMessage messageType, byte[] address, params byte[] parameters)
    {
        SendMessage(new BiDiBOutputMessage(address ?? DefaultInterfaceAddress, messageType, parameters));
    }

    public void SendMessage(BiDiBOutputMessage outputMessage)
    {
        if (outputMessage == null)
        {
            throw new ArgumentNullException(nameof(outputMessage));
        }

        outputMessage.SequenceNumber = GetNextSequenceNumber(outputMessage);
        AddToOutputQueue(outputMessage);
    }

    public void SendMessages(ICollection<BiDiBOutputMessage> outputMessages)
    {
        if (outputMessages == null)
        {
            return;
        }

        foreach (var outputMessage in outputMessages)
        {
            outputMessage.SequenceNumber = GetNextSequenceNumber(outputMessage);
        }

        AddToOutputQueue(outputMessages.Count == 1 ? outputMessages.First() : new MultiOutputMessage(outputMessages));
    }

    private void AddToOutputQueue(BiDiBOutputMessage outputMessage)
    {
        if (connectionService.ConnectionState.InterfaceState == InterfaceConnectionState.Disconnected)
        {
            logger.LogError("Interface is not connected! Message will not be transmitted!");
            return;
        }

        if (!outputMessageQueue.TryAdd(outputMessage))
        {
            logger.LogError("Adding message to output queue failed {Message}", outputMessage);
            outputMessageQueue.Add(outputMessage, cancellationTokenSource.Token);
        }
    }

    private static int GetMessageSize(byte[] messageBytes)
    {
        var lastDataIndex = 0;
        for (var i = 0; i < messageBytes.Length; i++)
        {
            var data = messageBytes[i];
            if (data != 0)
            {
                lastDataIndex = i;
            }
        }

        return lastDataIndex + 1;
    }

    public void ResetMessageSequenceNumber(byte[] address)
    {
        if (addressSequenceNumbers.ContainsKey(address.GetArrayValue()))
        {
            addressSequenceNumbers[address.GetArrayValue()] = 0;
        }
    }

    private byte GetNextSequenceNumber(BiDiBOutputMessage outputMessage)
    {
        if (outputMessage.MessageType >= BiDiBMessage.MSG_LOCAL_LOGON)
        {
            return 0;
        }

        var addressNumber = outputMessage.Address.GetArrayValue();
        var newSequenceNumber = addressSequenceNumbers.AddOrUpdate(addressNumber, 0,
            (_, oldValue) => (byte)(oldValue == 0xff ? 1 : oldValue + 1));

        return newSequenceNumber;
    }

    #endregion

    #region logging

    private void LogMessageInput(BiDiBInputMessage inputMessage)
    {
        if (!logger.IsEnabled(LogLevel.Debug))
        {
            return;
        }

        logger.LogDebug("{Message}", inputMessage);
        dataMessageLogger.Log(inputMessage);
    }

    private void LogMessageOutput(BiDiBOutputMessage outputMessage, byte[] messageBytes)
    {
        if (!logger.IsEnabled(LogLevel.Debug))
        {
            return;
        }

        logger.LogDebug("{Message}", outputMessage);

        if (outputMessage is MultiOutputMessage multiMessage)
        {
            dataMessageLogger.Log(messageBytes, "\"MULTI_MESSAGE\"");
            foreach (var message in multiMessage.Messages)
            {
                dataMessageLogger.Log(message);
            }
        }
        else
        {
            dataMessageLogger.Log(outputMessage);
        }
    }

    #endregion

    public void Register(IMessageReceiver messageReceiver)
    {
        if (messageReceiver == null || messageReceivers.ContainsKey(messageReceiver.GetHashCode()))
        {
            return;
        }

        messageReceivers.AddOrUpdate(messageReceiver.GetHashCode(), messageReceiver, (_, receiver) => receiver);
        UpdateReceiverCache();
    }

    public void Unregister(IMessageReceiver messageReceiver)
    {
        if (messageReceiver == null)
        {
            return;
        }

        if (messageReceivers.TryRemove(messageReceiver.GetHashCode(), out _))
        {
            UpdateReceiverCache();
        }
    }

    private void UpdateReceiverCache()
    {
        // Update the cached snapshot atomically
        cachedReceivers = [.. messageReceivers.Values];
        Interlocked.Increment(ref receiversVersion);
    }

    public void Dispose()
    {
        Cleanup();
        connectionService.DataReceived -= ProcessMessage;
        messageReceivers?.Clear();
        messageQueue?.Dispose();
        outputMessageQueue?.Dispose();
        cancellationTokenSource?.Dispose();
        inputQueueTask?.Dispose();
        outputQueueTask?.Dispose();
        threadLocalStopwatch?.Dispose();
    }
}