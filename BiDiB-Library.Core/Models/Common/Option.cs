using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.Common;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "OptionType")]
public class Option
{
    [XmlElement("description")]
    public Description[] Descriptions { get; set; }

    [XmlAttribute("value")]
    public byte Value { get; set; }

    [XmlAttribute("reset")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(false)]
    public bool Reset { get; set; }

    [XmlAttribute("disableOther")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(false)]
    public bool DisableOther { get; set; }
}