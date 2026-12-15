using System;
using System.Text.Json.Serialization;
using System.Xml.Serialization;
using org.bidib.Net.Core.Enumerations;
using NJsonIgnore = Newtonsoft.Json.JsonIgnoreAttribute;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlInclude(typeof(MacroParameterClockStart))]
[XmlInclude(typeof(MacroParameterRepeat))]
[XmlInclude(typeof(MacroParameterSlowdown))]
[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public abstract class MacroParameter
{
    [XmlIgnore]
    public abstract MacroParameterType Type { get; }
    
    [XmlIgnore]
    [JsonIgnore]
    [NJsonIgnore]
    public virtual byte[] Value { get; } = [];
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroParameterSlowdown : MacroParameter
{
    public override MacroParameterType Type => MacroParameterType.MacroParameterSlowdown;

    [XmlAttribute("speed")]
    public byte Speed { get; set; }

    public override byte[] Value => [Speed];
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroParameterRepeat : MacroParameter
{
    public override MacroParameterType Type => MacroParameterType.MacroParameterRepeat;

    [XmlAttribute("repetitions")]
    public byte Repetitions { get; set; }

    public override byte[] Value => [Repetitions];
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroParameterClockStart : MacroParameter
{
    public override MacroParameterType Type => MacroParameterType.MacroParameterClockStart;

    [XmlAttribute("isEnabled")]
    public bool IsEnabled { get; set; }

    [XmlAttribute("weekday")]
    public string Weekday { get; set; }

    [XmlAttribute("hour")]
    public string Hour { get; set; }

    [XmlAttribute("minute")]
    public string Minute { get; set; }

    [XmlAttribute("periodicalRepetition")]
    public string PeriodicalRepetition { get; set; }

    public override byte[] Value => [0x3f, 0xbf, 0x7f, 0xff];
}