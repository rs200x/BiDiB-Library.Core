using System.Linq;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_CS_DRIVE_STATE)]
public class CommandStationDriveStateMessage : CommandStationDriveBaseMessage
{
    public CommandStationDriveStateMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_CS_DRIVE_STATE, 10)
    {
        OptCode = MessageParameters[0];
        SetData([.. MessageParameters.Skip(1)]);
    }

    public byte OptCode { get;  }


    public override string ToString()
    {
        return $"{base.ToString()} O:{OptCode}";
    }
}
