using org.bidib.Net.Core.Enumerations;
using org.bidib.Net.Core.Utils;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace org.bidib.Net.Core.Models.Messages.Input;

public class CommandStationDriveBaseMessage(
    byte[] messageBytes,
    BiDiBMessage expectedMessageType,
    int expectedParameters)
    : BiDiBInputMessage(messageBytes, expectedMessageType, expectedParameters)
{
    protected void SetData(byte[] parameters)
    {
        if(parameters == null || parameters.Length < 9)
        {
            throw new ArgumentException(@"Parameters must be at least 9 bytes long.", nameof(parameters));
        }
        
        AddressLow = parameters[0];
        AddressHigh = Convert.ToByte(parameters[1] & 0x3f);

        SpeedStep = parameters[2];
        OutputValue = parameters[3];
        Speed = parameters[4] ^ 0x80;
        Direction = (parameters[4] & 128) == 128 ? DecoderDirection.ForwardDirection : DecoderDirection.BackwardDirection;
        FState04 = parameters[5];
        FState512 = parameters[6];
        FState1320 = parameters[7];
        FState2128 = parameters[8];

        var functionStates = new List<bool>();
        var fState04Array = new BitArray([FState04]);
        var lightState = fState04Array[4];
        functionStates.Add(lightState);
        functionStates.AddRange(fState04Array.OfType<bool>().Take(4));
        functionStates.AddRange(new BitArray([FState512]).OfType<bool>());
        functionStates.AddRange(new BitArray([FState1320]).OfType<bool>());
        functionStates.AddRange(new BitArray([FState2128]).OfType<bool>());

        FunctionStates = [.. functionStates];
    }

    public byte AddressLow { get; private set; }

    public byte AddressHigh { get; private set; }
    public byte SpeedStep { get; private set; }
    public byte OutputValue { get; private set; }
    public int Speed { get; private set; }
    public DecoderDirection Direction { get; private set; }
    public byte FState04 { get; private set; }
    public byte FState512 { get; private set; }
    public byte FState1320 { get; private set; }
    public byte FState2128 { get; private set; }

    public bool[] FunctionStates { get; private set; }

    public int DecoderAddress => (AddressHigh * 256) + AddressLow;

    public override string ToString()
    {
        return
            $"{base.ToString()} Dec:{DecoderAddress} F:{SpeedStep} O:{OutputValue} F04:{FState04.GetBitString()} "
            + $"F512:{FState512.GetBitString()} F1320:{FState1320.GetBitString()} "
            + $"F2128:{FState2128.GetBitString()} D:{Direction}";

    }
}
