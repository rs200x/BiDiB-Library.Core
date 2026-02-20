using Newtonsoft.Json;
using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Base class for CV objects
/// </summary>
[Serializable]
[JsonConverter(typeof(CvBaseConverter))]
public class CvBase : ModelBase
{
    [XmlAttribute("id")]
    public string Id { get; set; }

    [XmlAttribute("defaultValue")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(0)]
    public int DefaultValue { get; set; }

    [XmlAttribute("mode")]
    public CvMode Mode { get; set; }

    [XmlAttribute("pomWriteExclude")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(false)]
    public bool PomWriteExclude { get; set; }

    [XmlAttribute("possibleValues")]
    public string PossibleValues { get; set; }

    [XmlElement("valueCalculation")]
    public ValueCalculation ValueCalculation { get; set; }

    [XmlElement("description")]
    public Description[] Descriptions { get; set; }
}