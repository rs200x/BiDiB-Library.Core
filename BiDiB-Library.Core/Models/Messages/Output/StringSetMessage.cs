using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class StringSetMessage : StringMessage
{
    public StringSetMessage(byte[] address, StringNamespace @namespace, byte stringId, string value, byte[] target) :
        this(address, @namespace, stringId, value)
    {
        Target = target;

        if (@namespace == StringNamespace.ObjectNames)
        {
            Parameters = [(byte)Namespace, StringId, ..target, ..StringBytes];
        }
    }

    public StringSetMessage(byte[] address, StringNamespace @namespace, byte stringId, string value) : base(address,
        @namespace, stringId, value, BiDiBMessage.MSG_STRING_SET){}
    
    public byte[] Target { get; set; }

    public override string ToString() => $"{base.ToString()}, NS: {Namespace}, Id: {StringId}, Target: {Target.GetDataString()}, Size: {StringSize}, Value: {StringValue}";
}