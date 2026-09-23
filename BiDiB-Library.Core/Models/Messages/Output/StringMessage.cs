using System.Collections.Generic;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class StringMessage : BiDiBOutputMessage
{
    public StringMessage(byte[] address, StringNamespace @namespace, byte stringId, string value) : this(address,
        @namespace, stringId, value, BiDiBMessage.MSG_STRING){}
    
    public StringMessage(byte[] address, StringNamespace @namespace, byte stringId, string value, BiDiBMessage type) : base(address, type)
    {
        Namespace = @namespace;
        StringId = stringId;
        var trimmedValue = string.IsNullOrEmpty(value) ? string.Empty : value.Trim();
        StringValue = trimmedValue;

        // Namespace 0 is coded ISO 8859-1, all other namespaces are coded utf-8.
        StringBytes = trimmedValue.GetBytesWithLength(Namespace.GetStringEncoding());
        StringSize = StringBytes[0];

        var parameters = new List<byte> { (byte)Namespace, StringId };
        parameters.AddRange(StringBytes);
        Parameters = [..parameters];       
    }

    public string StringValue { get; }

    public byte StringSize { get; }
    
    protected byte[] StringBytes { get; }

    public byte StringId { get; }

    public StringNamespace Namespace { get; }

    public override string ToString() => $"{base.ToString()}, NS: {Namespace}, Id: {StringId}, Size: {StringSize}, Value: {StringValue}";
}