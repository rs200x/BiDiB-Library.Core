using System;
using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Messages.Input;

[InputMessage(BiDiBMessage.MSG_ACCESSORY_STATE)]
public class AccessoryStateMessage : BiDiBInputMessage
{
    public AccessoryStateMessage(byte[] messageBytes) : this(messageBytes, BiDiBMessage.MSG_ACCESSORY_STATE)
    {

    }

    protected AccessoryStateMessage(byte[] messageBytes, BiDiBMessage messageType) : base(messageBytes, messageType, 5)
    {
        Number = MessageParameters[0];
        Aspect = MessageParameters[1];
        Total = MessageParameters[2];
        Execute = MessageParameters[3];
        ExecutionState = GetExecutionState();
        Wait = MessageParameters[4];
        // Bit 7 of WAIT selects the time unit: 0 = 100ms steps (→ /10 to get seconds), 1 = 1s steps
        WaitTime = (Wait & 0x80) == 0x00 ? (Wait & 0x7F) / 10.0 : Wait & 0x7F;

        if (MessageParameters.Length <= 5) { return; }

        Options = new byte[MessageParameters.Length - 5];
        Array.Copy(MessageParameters, 5, Options, 0, Options.LongLength);
    }

    public byte[] Options { get; }

    public byte Wait { get; }

    public double WaitTime { get; }

    public byte Execute { get; }

    public AccessoryExecutionState ExecutionState { get; }

    public byte Total { get; }

    public byte Aspect { get; }

    public byte Number { get; }

    // Error code is in bits 5..0 of WAIT; bit 6 = HasMoreErrors, bit 7 = reserved
    public AccessoryErrorState ErrorState => (AccessoryErrorState)(Wait & 0x3F);

    public bool HasMoreErrors => (Wait & 0x40) == 0x40;


    private AccessoryExecutionState GetExecutionState()
    {
        AccessoryExecutionState executionState;

        // ASPECT=0xFE: emergency stop (all motion halted) — must be checked before the 0xFF unknown check
        if (Aspect == 0xFE)
        {
            executionState = AccessoryExecutionState.EmergencyStop;
        }
        // ASPECT=0xFF: state unknown
        else if (Aspect == 0xFF)
        {
            executionState = AccessoryExecutionState.Unknown;
        }
        // EXECUTE bit 7 set: error condition; WAIT carries the error code
        else if ((Execute & (byte)AccessoryState.BIDIB_ACC_STATE_ERROR) != 0x00)
        {
            executionState = AccessoryExecutionState.Error;
        }
        else
        {
            // normal operation (ASPECT 0..253, no error)
            switch (Execute & 0x03)
            {
                case (byte)AccessoryState.BIDIB_ACC_STATE_DONE:           // bit0=0, bit1=0: target reached, feedback verified
                case (byte)AccessoryState.BIDIB_ACC_STATE_NO_FB_AVAILABLE: // bit0=0, bit1=1: target reached, no feedback
                {
                    executionState = AccessoryExecutionState.Idle;
                    break;
                }
                default: // bit0=1: target not yet reached
                {
                    executionState = AccessoryExecutionState.Running;
                    break;
                }
            }
        }
        return executionState;
    }

    private string GetWaitInfo()
    {
        return ExecutionState != AccessoryExecutionState.Error && ExecutionState != AccessoryExecutionState.EmergencyStop ? $"=> {WaitTime}s" : $"=>{ErrorState}";
    }

    public override string ToString()
    {
        return $"{base.ToString()}, Accessory: {Number}, Aspect: {Aspect}, Total: {Total}, " +
               $"Execute: {Execute}>{ExecutionState}, Wait: {Wait}{GetWaitInfo()}, Options: {Options.GetDataString()}";
    }
}