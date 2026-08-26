using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class MacroPointConverter : PolymorphicArrayConverter<MacroPoint, MacroPointType>
{
    protected override MacroPoint CreateItem(MacroPointType typeValue) => typeValue switch
    {
        MacroPointType.MacroPointAccessoryNotification => new MacroPointAccessoryNotification(),
        MacroPointType.MacroPointCriticalSection => new MacroPointCriticalSection(),
        MacroPointType.MacroPointServoMoveQuery => new MacroPointServoMoveQuery(),
        MacroPointType.MacroPointDelay => new MacroPointDelay(),
        MacroPointType.MacroPointFlag => new MacroPointFlag(),
        MacroPointType.MacroPointInput => new MacroPointInput(),
        MacroPointType.MacroPointMacro => new MacroPointMacro(),
        MacroPointType.MacroPointOutputAnalog => new MacroPointOutputAnalog(),
        MacroPointType.MacroPointOutputBacklight => new MacroPointOutputBacklight(),
        MacroPointType.MacroPointOutputLight => new MacroPointOutputLight(),
        MacroPointType.MacroPointOutputSwitchPair => new MacroPointOutputSwitchPair(),
        MacroPointType.MacroPointOutputMotor => new MacroPointOutputMotor(),
        MacroPointType.MacroPointOutputServo => new MacroPointOutputServo(),
        MacroPointType.MacroPointOutputSound => new MacroPointOutputSound(),
        MacroPointType.MacroPointOutputSwitch => new MacroPointOutputSwitch(),
        _ => null
    };
}
