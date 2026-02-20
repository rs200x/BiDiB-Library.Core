using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.Common;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "ConditionType")]
public class Condition
{
    [XmlElement("condition")]
    public Condition[] Conditions { get; set; }

    [XmlAttribute("type")]
    public string Type { get; set; }

    [XmlAttribute("operation")]
    public string Operation { get; set; }

    [XmlAttribute("cv")]
    public string Cv { get; set; }

    [XmlAttribute("indexHigh")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexHigh { get; set; }

    [XmlAttribute("indexLow")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexLow { get; set; }

    [XmlAttribute("selection")]
    public string Selection { get; set; }

    [XmlAttribute("value")]
    public string Value { get; set; }
}