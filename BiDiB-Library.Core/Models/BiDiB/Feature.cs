using System;
using NJsonIgnore = Newtonsoft.Json.JsonIgnoreAttribute;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Feature : ModelBase
{
    private byte featureId;
    private byte value;

    [XmlAttribute("featureCodeId")]
    [JsonProperty("featureCodeId")]
    public byte FeatureId
    {
        get => featureId;
        set
        {
            featureId = value;
            FeatureType = (BiDiBFeature) value;
        }
    }

    [XmlAttribute("value")]
    public byte Value
    {
        get => value;
        set { Set(() => Value, ref this.value, value); }
    }

    [XmlAttribute("name")]
    public string Name { get; set; }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public BiDiBFeature FeatureType { get; private set; }

    public override string ToString() => $"{FeatureType}:{Value}";
}