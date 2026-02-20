using System.Collections.Generic;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class StringMessage : BiDiBOutputMessage
{
    public StringMessage(byte[] address, StringNamespace @namespace, byte stringId, string value) : base(address, BiDiBMessage.MSG_STRING)
    {
        Namespace = @namespace;
        StringId = stringId;
        StringSize = (byte)value.Trim().Length;
        StringValue = value;

        var parameters = new List<byte> { (byte)Namespace, StringId };
        var stringBytes = value.Trim().GetBytesWithLength();
        parameters.AddRange(stringBytes);
        Parameters = parameters.ToArray();       
    }

    public string StringValue { get; }

    public byte StringSize { get; }

    public byte StringId { get; }

    public StringNamespace Namespace { get; }

    public override string ToString() => $"{base.ToString()}, NS: {Namespace}, Id: {StringId}, Size: {StringSize}, Value: {StringValue}";
}