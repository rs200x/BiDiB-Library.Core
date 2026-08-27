using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace org.bidib.Net.Core.Enumerations;

[JsonConverter(typeof(StringEnumConverter))]
public enum MacroPointType
{
    Unknown = 0,
    MacroPointAccessoryNotification = 1,
    MacroPointCriticalSection = 2,
    MacroPointServoMoveQuery = 3,
    MacroPointDelay = 4,
    MacroPointFlag = 5,
    MacroPointInput = 6,
    MacroPointMacro = 7,
    MacroPointOutputAnalog = 8,
    MacroPointOutputBacklight = 9,
    MacroPointOutputLight = 10,
    MacroPointOutputSwitchPair = 11,
    MacroPointOutputMotor = 12,
    MacroPointOutputServo = 13,
    MacroPointOutputSound = 14,
    MacroPointOutputSwitch = 15
}