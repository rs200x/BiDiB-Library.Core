using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_CS_DCCA_ACK)]
public class CommandStationDccaAckMessage : BiDiBInputMessage
{
    public CommandStationDccaAckMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_CS_DCCA_ACK, 2)
    {
        OptCode = (DccaOptCode)MessageParameters[0];
        Ack = MessageParameters[1];
    }

    public DccaOptCode OptCode { get; }
    
    public byte Ack { get; }

    public override string ToString()
    {
        return $"{base.ToString()} OP:{OptCode} AC:{Ack}";
    }
}