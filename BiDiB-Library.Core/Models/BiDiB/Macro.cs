using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Macros
{
    [XmlElement("macro")]
    public Macro[] Items { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Macro
{
    [XmlArray("macroParameters")]
    [XmlArrayItem("macroParameter",IsNullable = false)]
    [JsonConverter(typeof(MacroParameterConverter))]
    [JsonProperty(Order = 1)]
    public MacroParameter[] MacroParameters { get; set; }

    [XmlArray("macroPoints")]
    [XmlArrayItem("macroPoint", IsNullable = false)]
    [JsonConverter(typeof(MacroPointConverter))]
    [JsonProperty(Order = 2)]
    public MacroPoint[] MacroPoints { get; set; }

    [XmlAttribute("number")]
    [JsonProperty(Order = 4)]
    public int Number { get; set; }

    
    [XmlAttribute("name")]
    [JsonProperty(Order = 3)]
    public string Name { get; set; }
}