using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.Xml;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Detection type class
/// </summary>
[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "DetectionType")]
public class Detection
{
    [XmlElement("cv", typeof(Cv))]
    [XmlElement("cvGroup", typeof(CvGroup))]
    [XmlElement("conditions", typeof(Conditions))]
    public object[] Items { get; set; }

    [XmlAttribute("type")]
    public DetectionType Type { get; set; }

    [XmlAttribute("displayFormat", DataType = XmlDataTypes.Token)]
    public string DisplayFormat { get; set; }

    [XmlAttribute("indexHigh")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexHigh { get; set; }

    [XmlAttribute("indexLow")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int IndexLow { get; set; }

    [XmlAttribute("value")]
    public string Value { get; set; }

    [XmlAttribute("valueName")]
    public string ValueName { get; set; }
}