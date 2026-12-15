using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlType("ConfigurationVariable", Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class ConfigurationVariable
{
    [XmlAttribute("name")]
    [JsonProperty(Order = 2)]
    public string Name { get; set; }

    [XmlAttribute("defaultValue")]
    [JsonProperty(Order = 4)]
    public string DefaultValue { get; set; }
    
    [XmlAttribute("value")] 
    [JsonProperty(Order = 3)]
    public string Value { get; set; }
    
    [XmlAttribute("description")]
    [JsonProperty(Order = 1)]
    public string Description { get; set; }
    
    [XmlAttribute("timeout")] 
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool Timeout { get; set; }
}
