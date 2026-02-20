using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace org.bidib.Net.Core.Models.Common;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "CVType")]
public class Cv : CvBase
{
    private byte value;
    private byte newValue;

    [XmlElement("conditions")]
    public Conditions Conditions { get; set; }

    [XmlElement("bit", typeof(Bit))]
    [XmlElement("bitSelection", typeof(BitSelection))]
    [XmlElement("group", typeof(Group))]
    [XmlElement("partial", typeof(Partial))]
    [JsonConverter(typeof(CvOptionItemConverter))]
    public object[] Items { get; set; }

    [XmlAttribute("number")]
    public ushort Number { get; set; }
    
    [XmlAttribute("type")]
    public CvType Type{ get; set; }

    [XmlAttribute("indexHigh")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue((byte)0)]
    public byte IndexHigh { get; set; }

    [XmlAttribute("indexLow")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue((byte)0)]
    public byte IndexLow { get; set; }

    [XmlAttribute("initialRead")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(false)]
    public bool InitialRead { get; set; }
        
    [XmlElement("image")]
    public Image[] Images { get; set; }

    [XmlAttribute("isCustom")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    [DefaultValue(false)]
    public bool IsCustom { get; set; }

    [XmlIgnore]
    [JsonIgnore]
    public byte Value
    {
        get => value;
        set { Set(() => Value, ref this.value, value); }
    }

    [XmlIgnore]
    [JsonIgnore]
    public byte NewValue
    {
        get => newValue;
        set { Set(() => NewValue, ref newValue, value); }
    }

    [XmlIgnore]
    [JsonIgnore]
    public string FullNumber => $"{Number}.{IndexHigh}.{IndexLow}";

    [XmlIgnore]
    [JsonIgnore]
    public Description[] GroupDescriptions { get; set; }

    [XmlIgnore]
    [JsonIgnore]
    public bool HasChanges => Value != NewValue;

    [XmlIgnore]
    [JsonIgnore]
    public bool HasValidValue { get; set; } = true;

    #region Overrides of Object

    public override string ToString()
    {
        return $"Number: {FullNumber}, V: {Value}, NV: {NewValue}, M: {Mode}";
    }

    #endregion
}