using System.Collections.Generic;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class StringGetMessage : BiDiBOutputMessage
{
    public StringGetMessage(byte[] address, StringNamespace @namespace, byte stringId, byte[] target) :
        base(address, BiDiBMessage.MSG_STRING_GET)
    {
        Target = target;
        Namespace = @namespace;
        StringId = stringId;

        var parameters = new List<byte> { (byte)Namespace, StringId };
        
        if (@namespace == StringNamespace.ObjectNames)
        {
            parameters.AddRange(target);
        }
        
        Parameters = [..parameters]; 
    }

    public byte StringId { get; }

    public StringNamespace Namespace { get; }
 
    public byte[] Target { get; set; }

    public override string ToString() => $"{base.ToString()}, NS: {Namespace}, Id: {StringId}, Target: {Target.GetDataString()}";
}