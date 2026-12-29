using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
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
    [JsonIgnore]
    public string IndexHighValue
    {
        get => IndexHigh.HasValue ? IndexHigh.Value.ToString(CultureInfo.CurrentCulture) : null;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                IndexHigh = int.Parse(value, CultureInfo.CurrentCulture);
            }
        }
    }

    [JsonProperty("indexHigh", DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(null)]
    [XmlIgnore]
    public int? IndexHigh { get; set; }

    [XmlAttribute("indexLow")]
    [JsonIgnore]
    public string IndexLowValue
    {
        get => IndexLow.HasValue ? IndexLow.Value.ToString(CultureInfo.CurrentCulture) : null;
        set
        {
            if (!string.IsNullOrEmpty(value))
            {
                IndexLow = int.Parse(value, CultureInfo.CurrentCulture);
            }
        }
    }

    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [XmlIgnore]
    public int? IndexLow { get; set; }

    [XmlAttribute("value")]
    public string Value { get; set; }

    [XmlAttribute("valueName")]
    public string ValueName { get; set; }
}