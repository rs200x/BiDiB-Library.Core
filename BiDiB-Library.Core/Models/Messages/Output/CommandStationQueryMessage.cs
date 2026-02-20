namespace org.bidib.Net.Core.Models.Messages.Output;

public class CommandStationQueryMessage : BiDiBOutputMessage
{
    public CommandStationQueryMessage(byte[] address) : base(address, BiDiBMessage.MSG_CS_QUERY)
    {
        Parameters = [0x81];
    }
}