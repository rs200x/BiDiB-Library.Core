using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Class representing single item of value calculation
/// </summary>
[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "ItemType")]
public class ValueCalculationItem
{
    [XmlElement("item")]
    public ValueCalculationItem[] Items { get; set; }

    [XmlAttribute("type")]
    public ValueCalculationItemType Type { get; set; }

    [XmlAttribute("value")]
    public string Value { get; set; }

    [XmlAttribute("number")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue((ushort)0)]
    public ushort Number { get; set; }

    [XmlAttribute("indexLow")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexLow { get; set; }

    [XmlAttribute("indexHigh")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexHigh { get; set; }
}