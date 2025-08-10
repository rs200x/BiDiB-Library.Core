using System.Collections.Generic;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Output;

public class FirmwareUpdateOperationMessage : BiDiBOutputMessage
{
    public FirmwareUpdateOperationMessage(byte[] address, byte[] uniqueId, FirmwareUpdateOperation operation) : base(address, BiDiBMessage.MSG_FW_UPDATE_OP)
    {
        Operation = operation;

        if (operation == FirmwareUpdateOperation.BIDIB_MSG_FW_UPDATE_OP_ENTER)
        {
            var parameters = new List<byte>(uniqueId);
            parameters.Insert(0, (byte)operation);
            Parameters = [.. parameters];
        }

        if (operation is FirmwareUpdateOperation.BIDIB_MSG_FW_UPDATE_OP_DONE or FirmwareUpdateOperation.BIDIB_MSG_FW_UPDATE_OP_EXIT)
        {
            Parameters = [(byte)operation];
        }
    }

    public FirmwareUpdateOperationMessage(byte[] address, FirmwareUpdateOperation operation, byte destination) : base(address, BiDiBMessage.MSG_FW_UPDATE_OP)
    {
        Operation = operation;
        Parameters = [(byte) operation, destination];
    }

    public FirmwareUpdateOperationMessage(byte[] address, FirmwareUpdateOperation operation, byte[] data) : base(address, BiDiBMessage.MSG_FW_UPDATE_OP)
    {
        Operation = operation;
        var parameters = new List<byte>(data);
        parameters.Insert(0, (byte)operation);
        Parameters = [.. parameters];
    }

    public FirmwareUpdateOperation Operation { get; }

    public override string ToString() => $"{base.ToString()} O:{Operation} D:{Parameters.GetDataString()}";
}