using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace org.bidib.Net.Core.Enumerations;

[JsonConverter(typeof(StringEnumConverter))]
public enum MacroParameterType
{
    MacroParameterSlowdown = 1,
    MacroParameterRepeat = 2,
    MacroParameterClockStart = 3
}