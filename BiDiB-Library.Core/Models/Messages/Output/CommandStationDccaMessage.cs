using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class CommandStationDccaMessage : BiDiBOutputMessage
{
    public CommandStationDccaMessage(byte[] address, DccaOptCode optCode, params byte[] parameters) 
        : base(address, BiDiBMessage.MSG_CS_DCCA)
    {
        OptCode = optCode;
        Parameters = [(byte)optCode, .. parameters];
    }

    public DccaOptCode OptCode { get; }

    public override string ToString()
    {
        return $"{base.ToString()} OP:{OptCode} Data: {Parameters.GetDataString()}";
    }
}