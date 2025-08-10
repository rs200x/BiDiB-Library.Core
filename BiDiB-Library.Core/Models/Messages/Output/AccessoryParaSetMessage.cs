using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class AccessoryParaSetMessage : BiDiBOutputMessage
{
    public AccessoryParaSetMessage(byte[] address, byte number, AccessoryParameter parameter, byte[] data) : base(address, BiDiBMessage.MSG_ACCESSORY_PARA_SET)
    {
        AccessoryNumber = number;
        Parameter = parameter;
        Data = data;

        Parameters = [number, (byte)parameter, ..data];
    }

    public byte AccessoryNumber { get; }

    public AccessoryParameter Parameter { get; }

    public byte[] Data { get; }


    public override string ToString() => $"{base.ToString()} A:{AccessoryNumber} P:{Parameter}, P: {Data.GetDataString()}";
}