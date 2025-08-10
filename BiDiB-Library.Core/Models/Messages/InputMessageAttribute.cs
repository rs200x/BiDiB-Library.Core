using System;

namespace org.bidib.Net.Core.Models.Messages;

[AttributeUsage(AttributeTargets.Class)]
internal class InputMessageAttribute(BiDiBMessage messageType) : Attribute
{
    internal BiDiBMessage MessageType { get; } = messageType;
}
