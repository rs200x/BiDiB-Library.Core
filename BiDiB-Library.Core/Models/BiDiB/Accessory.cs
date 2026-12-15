using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Newtonsoft.Json;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Accessories
{
    [XmlElement("accessory")]
    public Accessory[] Accessory { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Accessory : ModelBase
{
    private AccessoryExecutionState executionState;
    private byte activeAspect;
    private string name;
    private byte? switchTime;


    [XmlArray("aspects")]
    [XmlArrayItem("aspect", IsNullable = false)]
    [JsonProperty(Order = 1)]
    public Aspect[] Aspects { get; set; }

    [XmlAttribute("number")]
    [JsonProperty(Order = 3)]
    public byte Number { get; set; }

    [XmlAttribute("name")]
    [JsonProperty(Order = 2)]
    public string Name
    {
        get => name;
        set => Set(() => Name, ref name, value);
    }

    [XmlAttribute("startupState")]
    [JsonProperty(Order = 4, DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int StartupState { get; set; }

    [XmlAttribute("macroMapped")]
    [JsonProperty(Order = 5, DefaultValueHandling = DefaultValueHandling.Ignore)]
    public bool MacroMapped { get; set; }

    [XmlIgnore]
    [JsonIgnore]
    public byte? SwitchTime
    {
        get => switchTime;
        set => Set(()=>SwitchTime, ref switchTime, value);
    }

    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [JsonIgnore]
    public AccessoryExecutionState ExecutionState
    {
        get => executionState;
        set => Set(() => ExecutionState, ref executionState, value);
    }

    [XmlIgnore]
    [JsonIgnore]
    public byte ActiveAspect
    {
        get => activeAspect;
        set => Set(() => ActiveAspect, ref activeAspect, value);
    }

    [JsonIgnore]
    [XmlIgnore]
    public IDictionary<AccessoryParameter, byte[]> Parameters { get; } = new Dictionary<AccessoryParameter, byte[]>();

    public override string ToString()
    {
        return $"{Number:D2}: {(!string.IsNullOrEmpty(Name) ? Name : $"Accessory{Number}")}";
    }
}