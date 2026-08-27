using System;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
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
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public abstract class Port
{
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
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class InputKey : Port
{
    public override NodePortType Type => NodePortType.InputKey;

    [XmlAttribute("ioInputBehaviour")]
    public IoInputBehaviour IoInputBehaviour { get; set; }
    
    [XmlAttribute("switchOffTime")]
    public int SwitchOffTime { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputAnalog : Port
{
    public override NodePortType Type => NodePortType.OutputAnalog;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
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
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputLight : Port
{
    public override NodePortType Type => NodePortType.OutputLight;

    [XmlAttribute("brightnessOff")]
    public int BrightnessOff { get; set; }

    [XmlAttribute("brightnessOn")]
    public int BrightnessOn { get; set; }

    [XmlAttribute("dimmingDownSpeed")]
    public int DimmingDownSpeed { get; set; }

    [XmlAttribute("dimmingUpSpeed")]
    public int DimmingUpSpeed { get; set; }

    [XmlAttribute("rgbValue")]
    public int Rgb { get; set; }
    
    [XmlAttribute("transitionTime")]
    public int TransitionTime { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputMotor : Port
{
    public override NodePortType Type => NodePortType.OutputMotor;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputServo : Port
{
    public override NodePortType Type => NodePortType.OutputServo;

    [XmlAttribute("lowerLimit")]
    public int LowerLimit { get; set; }

    [XmlAttribute("upperLimit")]
    public int UpperLimit { get; set; }

    [XmlAttribute("movingTime")]
    public int MovingTime { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputSound : Port
{
    public override NodePortType Type => NodePortType.OutputSound;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputSwitch : Port
{
    public override NodePortType Type => NodePortType.OutputSwitch;
    
    [XmlAttribute("ioBehaviour")]
    public IoBehaviour IoBehaviour { get; set; }

    [XmlAttribute("switchOffTime")]
    public int SwitchOffTime { get; set; }

    [XmlAttribute("ioSwitchBehaviour")]
    public IoSwitchBehaviour IoSwitchBehaviour { get; set; }
    
    [XmlAttribute("loadType")]
    public LoadType LoadType { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl)]
public class OutputSwitchPair : Port
{
    public override NodePortType Type => NodePortType.OutputSwitchPair;
    
    [XmlAttribute("switchOffTime")]
    public int SwitchOffTime { get; set; }
    
    [XmlAttribute("loadType")]
    public LoadType LoadType { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl, TypeName = "IOBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoBehaviour
{
    OUTPUT,
    HIGH_PULSE,
    LOW_PULSE,
    TRI_STATE,
    INPUT_PULLUP,
    INPUT_PULLDOWN,
    OUTPUT_LOW_ACTIVE,
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl, TypeName = "IOSwitchBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoSwitchBehaviour
{
    LOW,
    HIGH,
    Z,
    WEAK_LOW,
    WEAK_HIGH
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl, TypeName = "IOInputBehaviour")]
[JsonConverter(typeof(StringEnumConverter))]
public enum IoInputBehaviour
{
    ACTIVE_LOW,
    ACTIVE_HIGH,
    ACTIVE_LOW_PULLUP,
    ACTIVE_HIGH_PULLDOWN
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB20NamespaceUrl, TypeName = "LoadType")]
[JsonConverter(typeof(StringEnumConverter))]
public enum LoadType
{
    SWICH_ONLY,
    RESISTIVE,
    MAG_COIL_NO_LIMITSTOP,
    MAG_COIL_WITH_LIMITSTOP,
    UNKNOWN
}