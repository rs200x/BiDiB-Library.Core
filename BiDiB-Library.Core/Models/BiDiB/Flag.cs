using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlType("Flag", Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Flag
{
    [XmlAttribute("name")] public string Name { get; set; }
    [XmlAttribute("number")] public int Number { get; set; }
}
