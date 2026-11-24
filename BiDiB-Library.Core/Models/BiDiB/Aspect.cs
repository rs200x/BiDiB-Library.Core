using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Aspect : ModelBase
{
    private string name;

    [XmlAttribute("number")]
    [JsonProperty(Order = 3)]
    public int Number { get; set; }

    
    [XmlAttribute("name")]
    [JsonProperty(Order = 2)]
    public string Name
    {
        get => name;
        set => Set(() => Name, ref name, value);
    }


    [XmlAttribute("macroNumber")]
    [JsonProperty(Order = 1, DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int MacroNumber { get; set; }

    public override string ToString()
    {
        return $"{Number:D2}: {(!string.IsNullOrEmpty(Name) ? Name : $"Aspect_{Number}")}";
    }
}