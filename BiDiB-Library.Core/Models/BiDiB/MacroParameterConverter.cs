using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class MacroParameterConverter : PolymorphicArrayConverter<MacroParameter, MacroParameterType>
{
    protected override MacroParameter CreateItem(MacroParameterType typeValue) => typeValue switch
    {
        MacroParameterType.MACRO_PARA_REPEAT => new MacroParameterRepeat(),
        MacroParameterType.MACRO_PARA_SLOWDOWN => new MacroParameterSlowdown(),
        MacroParameterType.MACRO_PARA_START_CLK => new MacroParameterClockStart(),
        _ => null
    };
}
