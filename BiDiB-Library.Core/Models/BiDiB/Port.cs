using System;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlInclude(typeof(OutputSwitch))]
[XmlInclude(typeof(OutputSwitchPair))]
[XmlInclude(typeof(OutputSound))]
[XmlInclude(typeof(OutputServo))]
[XmlInclude(typeof(OutputMotor))]
[XmlInclude(typeof(OutputLight))]
[XmlInclude(typeof(OutputBacklight))]
[XmlInclude(typeof(OutputAnalog))]
[XmlInclude(typeof(InputKey))]
[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public abstract class Port
{
    [XmlElement("configX")]
    [JsonConverter(typeof(ConfigXConverter))]
    [JsonProperty(Order = 0)]
    public ConfigX[] ConfigX { get; set; }

    [XmlAttribute("number")]
    [JsonProperty(Order = 3)]
    public int Number { get; set; }

    [XmlAttribute("name")]
    [JsonProperty(Order = 2)]
    public string Name { get; set; }

    [XmlAttribute("disabled")]
    [JsonProperty(Order = 1)]
    public bool Disabled { get; set; }
    
    public abstract NodePortType Type { get; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class InputKey : Port
{
    public override NodePortType Type => NodePortType.InputKey;

    [XmlAttribute("ioInputBehaviour")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public IoInputBehaviour IoInputBehaviour { get; set; }
    
    [XmlAttribute("switchOffTime")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int SwitchOffTime { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputAnalog : Port
{
    public override NodePortType Type => NodePortType.OutputAnalog;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputBacklight : Port
{
    public override NodePortType Type => NodePortType.OutputBacklight;

    [XmlAttribute("dimmingDownSpeed")]
    public int DimmingDownSpeed { get; set; }

    [XmlAttribute("dimmingUpSpeed")]
    public int DimmingUpSpeed { get; set; }

    [XmlAttribute("dmxChannel")]
    public int DmxChannel { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputLight : Port
{
    public override NodePortType Type => NodePortType.OutputLight;

    [XmlAttribute("brightnessOff")]
    //[JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int BrightnessOff { get; set; }

    [XmlAttribute("brightnessOn")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int BrightnessOn { get; set; }

    [XmlAttribute("dimmingDownSpeed")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int DimmingDownSpeed { get; set; }

    [XmlAttribute("dimmingUpSpeed")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int DimmingUpSpeed { get; set; }

    [XmlAttribute("rgbValue")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int Rgb { get; set; }
    
    [XmlAttribute("transitionTime")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int TransitionTime { get; set; }

    [XmlAttribute("outputMap")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int OutputMap { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputMotor : Port
{
    public override NodePortType Type => NodePortType.OutputMotor;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputServo : Port
{
    public override NodePortType Type => NodePortType.OutputServo;

    [XmlAttribute("lowerLimit")]
    public int LowerLimit { get; set; }

    [XmlAttribute("upperLimit")]
    public int UpperLimit { get; set; }

    [XmlAttribute("movingTime")]
    public int MovingTime { get; set; }

    [XmlAttribute("curveFormUp")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int CurveFormUp { get; set; }

    [XmlAttribute("curveFormDown")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int CurveFormDown { get; set; }

    [XmlAttribute("servoExtra")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int ServoExtra { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputSound : Port
{
    public override NodePortType Type => NodePortType.OutputSound;

    [XmlAttribute("pulseTime")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int PulseTime { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputSwitch : Port
{
    public override NodePortType Type => NodePortType.OutputSwitch;
    
    [XmlAttribute("ioBehaviour")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public IoBehaviour IoBehaviour { get; set; }

    [XmlAttribute("switchOffTime")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int SwitchOffTime { get; set; }

    [XmlAttribute("ioSwitchBehaviour")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public IoSwitchBehaviour IoSwitchBehaviour { get; set; }
    
    [XmlAttribute("loadType")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public LoadType LoadType { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class OutputSwitchPair : Port
{
    public override NodePortType Type => NodePortType.OutputSwitchPair;
    
    [XmlAttribute("switchOffTime")]
    public int SwitchOffTime { get; set; }
    
    [XmlAttribute("loadType")]
    public LoadType LoadType { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl, TypeName = "IOBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoBehaviour
{
    Output,
    HighPulse,
    LowPulse,
    TriState,
    InputPullup,
    InputPulldown,
    OutputLowActive,
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl, TypeName = "IOSwitchBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoSwitchBehaviour
{
    Low,
    High,
    Z,
    WeakLow,
    WeakHigh
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl, TypeName = "IOInputBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoInputBehaviour
{
    ActiveLow,
    ActiveHigh,
    ActiveLowPullup,
    ActiveHighPulldown
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl, TypeName = "LoadType")]
[JsonConverter(typeof(StringEnumConverter))]
public enum LoadType
{
    SwitchOnly,
    Resistive,
    MagCoilNoLimitstop,
    MagCoilWithLimitstop,
    Unknown
}