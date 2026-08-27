using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace org.bidib.Net.Core.Enumerations;

[JsonConverter(typeof(StringEnumConverter))]
public enum NodePortType
{
    Unknown = 0,
    InputKey = 1,
    OutputAnalog = 2,
    OutputBacklight = 3,
    OutputLight = 4,
    OutputMotor = 5,
    OutputServo = 6,
    OutputSound = 7,
    OutputSwitch = 8,
    OutputSwitchPair = 9
}