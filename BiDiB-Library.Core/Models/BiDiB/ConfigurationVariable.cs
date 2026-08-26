using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlType("ConfigurationVariable", Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class ConfigurationVariable
{
    [XmlAttribute("name")] public string Name { get; set; }
    [XmlAttribute("value")] public string Value { get; set; }
    [XmlAttribute("description")]
    public string Description { get; set; }
    [XmlAttribute("timeout")] public bool Timeout { get; set; }
}
