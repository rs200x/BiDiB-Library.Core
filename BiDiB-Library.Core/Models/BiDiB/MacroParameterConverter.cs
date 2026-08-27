using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class MacroParameterConverter : PolymorphicArrayConverter<MacroParameter, MacroParameterType>
{
    protected override MacroParameter CreateItem(MacroParameterType typeValue) => typeValue switch
    {
        MacroParameterType.MacroParameterRepeat => new MacroParameterRepeat(),
        MacroParameterType.MacroParameterSlowdown => new MacroParameterSlowdown(),
        MacroParameterType.MacroParameterClockStart => new MacroParameterClockStart(),
        _ => null
    };
}
