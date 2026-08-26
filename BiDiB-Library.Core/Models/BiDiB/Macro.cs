using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class Macros
{
    [XmlElement("macro")]
    public Macro[] Items { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class Macro
{
    [XmlArray("macroParameters")]
    [XmlArrayItem("macroParameter",IsNullable = false)]
    [JsonConverter(typeof(MacroParameterConverter))]
    public MacroParameter[] MacroParameters { get; set; }

    [XmlArray("macroPoints")]
    [XmlArrayItem("macroPoint", IsNullable = false)]
    [JsonConverter(typeof(MacroPointConverter))]
    public MacroPoint[] MacroPoints { get; set; }

    [XmlAttribute("number")]
    public int Number { get; set; }

    
    [XmlAttribute("name")]
    public string Name { get; set; }
}