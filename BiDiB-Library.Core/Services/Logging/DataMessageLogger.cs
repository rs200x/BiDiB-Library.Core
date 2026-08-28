using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Logging;
using org.bidib.Net.Core.Models.Messages.Input;
using org.bidib.Net.Core.Models.Messages.Output;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Services.Logging;

public interface IDataMessageLogger : ILoggingService
{
    void Log(BiDiBInputMessage inputMessage);
    void Log(BiDiBOutputMessage outputMessage);
    
    void Log(byte[] messageBytes, string type);
}

[Export(typeof(IDataMessageLogger))]
[PartCreationPolicy(CreationPolicy.Shared)]
[method: ImportingConstructor]
public partial class DataMessageLogger(ILoggerFactory loggerFactory) : IDataMessageLogger
{
    private readonly ILogger logger  = loggerFactory.CreateLogger(BiDiBConstants.LoggerContextMessage);

    public void Log(BiDiBInputMessage inputMessage)
    {
        if(inputMessage == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
#pragma warning disable CA1873
        LogDataMessage(inputMessage.ToString(), inputMessage.Message.GetDataString());
#pragma warning restore CA1873
    }

    public void Log(BiDiBOutputMessage outputMessage)
    {
        if(outputMessage == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
#pragma warning disable CA1873
        LogDataMessage(outputMessage.ToString(), outputMessage.GetMessageBytes().GetDataString());
#pragma warning restore CA1873
    }
    
    public void Log(byte[] messageBytes, string type)
    {
        if(messageBytes == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
        
#pragma warning disable CA1873
        LogDataMessageWithPrefix(BiDiBConstants.OutMessagePrefix, type, messageBytes.GetDataString());
#pragma warning restore CA1873
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "{Message} {DataString}")]
    private partial void LogDataMessage(string message, string dataString);
    
    [LoggerMessage(Level = LogLevel.Debug, Message = "{MessagePrefix} {Type,-25} {DataString}")]
    private partial void LogDataMessageWithPrefix(string messagePrefix, string type, string dataString);
}