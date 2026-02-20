using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_BM_CURRENT)]
public class FeedbackCurrentMessage : FeedbackMessage
{
    public FeedbackCurrentMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_BM_CURRENT, 2)
    {
        Value = MessageParameters[1].CalculateBoosterCurrent();
    }

    public int Value { get; }

    public override string ToString()
    {
        return $"{base.ToString()}, V: {Value}";
    }
}