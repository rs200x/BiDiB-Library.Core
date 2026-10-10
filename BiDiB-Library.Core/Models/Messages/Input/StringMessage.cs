using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_STRING)]
public class StringMessage : BiDiBInputMessage
{
    public StringMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_STRING, 3)
    {
        Namespace = (StringNamespace)MessageParameters[0];
        StringId = MessageParameters[1];

        switch (Namespace)
        {
            case StringNamespace.NodeInfo:
                {
                    StringSize = MessageParameters[2];

                    // Namespace 0 is coded ISO 8859-1, all other namespaces are coded utf-8.
                    StringValue = StringSize > 0
                        ? Namespace.GetStringEncoding().GetString(MessageParameters, 3, StringSize)
                        : string.Empty;
                    break;
                }
            case StringNamespace.ManufacturerNames:
            case StringNamespace.ObjectNames:
                {
                    StringSize = MessageParameters[4];

                    // Namespace 0 is coded ISO 8859-1, all other namespaces are coded utf-8.
                    StringValue = StringSize > 0
                        ? Namespace.GetStringEncoding().GetString(MessageParameters, 5, StringSize)
                        : string.Empty;
                    break;
                }
        }
   
    }

    public string StringValue { get; }

    public byte StringSize { get; }

    public byte StringId { get; }

    public StringNamespace Namespace { get; }

    public override string ToString() => $"{base.ToString()}, NS: {Namespace}, Id: {StringId}, Size: {StringSize}, Value: {StringValue}";
}