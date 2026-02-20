namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_CS_DRIVE_MANUAL)]
public class CommandStationDriveManualMessage : CommandStationDriveBaseMessage
{
    public CommandStationDriveManualMessage(byte[] messageBytes) : base(messageBytes, BiDiBMessage.MSG_CS_DRIVE_MANUAL, 9)
    {
        SetData(MessageParameters);
    }
}
