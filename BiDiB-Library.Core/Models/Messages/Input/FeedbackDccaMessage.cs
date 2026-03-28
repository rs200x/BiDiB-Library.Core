using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;
using System.Linq;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_BM_DCCA)]
public class FeedbackDccaMessage : BiDiBInputMessage
{
    public FeedbackDccaMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_BM_DCCA, 5)
    {
        OptCode = (DccaOptCode)MessageParameters[1];
        DecoderId = [.. MessageParameters.Skip(2).Take(4)];
        ManufacturerId = [..MessageParameters.Skip(6).Take(2)];
        PayLoad = [.. MessageParameters.Skip(8).Take(MessageParameters.Length - 8)];
    }

    public DccaOptCode OptCode { get; }

    public byte[] DecoderId { get; }

    public byte[] ManufacturerId { get; }

    public byte[] PayLoad { get; }

    public override string ToString()
    {
        return $"{base.ToString()}, Opt: {OptCode},  DID: {DecoderId.GetDataString()}, MID: {ManufacturerId.GetDataString()}, Payload: {PayLoad.GetDataString()}";
    }
}