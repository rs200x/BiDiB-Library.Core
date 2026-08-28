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
[SuppressMessage("Performance", "CA1873:Avoid potentially expensive logging")]
public partial class DataMessageLogger(ILoggerFactory loggerFactory) : IDataMessageLogger
{
    private readonly ILogger logger  = loggerFactory.CreateLogger(BiDiBConstants.LoggerContextMessage);

    public void Log(BiDiBInputMessage inputMessage)
    {
        if(inputMessage == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
        LogDataMessage(inputMessage.ToString(), inputMessage.Message.GetDataString());
    }

    public void Log(BiDiBOutputMessage outputMessage)
    {
        if(outputMessage == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
        LogDataMessage(outputMessage.ToString(), outputMessage.GetMessageBytes().GetDataString());
    }
    
    public void Log(byte[] messageBytes, string type)
    {
        if(messageBytes == null || !logger.IsEnabled(LogLevel.Debug)) { return; }
        
        LogDataMessageWithPrefix(BiDiBConstants.OutMessagePrefix, type, messageBytes.GetDataString());
    }

    [LoggerMessage(Level = LogLevel.Debug, Message = "{Message} {DataString}")]
    private partial void LogDataMessage(string message, string dataString);
    
    [LoggerMessage(Level = LogLevel.Debug, Message = "{MessagePrefix} {Type,-25} {DataString}")]
    private partial void LogDataMessageWithPrefix(string messagePrefix, string type, string dataString);
}