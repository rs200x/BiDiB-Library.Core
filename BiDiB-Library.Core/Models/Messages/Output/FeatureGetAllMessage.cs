namespace org.bidib.Net.Core.Models.Messages.Output;

public class FeatureGetAllMessage : BiDiBOutputMessage
{
    public FeatureGetAllMessage(byte[] address, bool requestStreaming) : base(address, BiDiBMessage.MSG_FEATURE_GETALL)
    {
        if(requestStreaming)
        {
            Parameters = [0x01];
        }
    }
}