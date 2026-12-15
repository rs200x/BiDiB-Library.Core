using System;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlInclude(typeof(MacroPointOutput))]
[XmlInclude(typeof(MacroPointOutputSwitch))]
[XmlInclude(typeof(MacroPointOutputSwitchPair))]
[XmlInclude(typeof(MacroPointOutputSound))]
[XmlInclude(typeof(MacroPointOutputServo))]
[XmlInclude(typeof(MacroPointOutputMotor))]
[XmlInclude(typeof(MacroPointOutputLight))]
[XmlInclude(typeof(MacroPointOutputBacklight))]
[XmlInclude(typeof(MacroPointOutputAnalog))]
[XmlInclude(typeof(MacroPointMacro))]
[XmlInclude(typeof(MacroPointInput))]
[XmlInclude(typeof(MacroPointFlag))]
[XmlInclude(typeof(MacroPointDelay))]
[XmlInclude(typeof(MacroPointCriticalSection))]
[XmlInclude(typeof(MacroPointServoMoveQuery))]
[XmlInclude(typeof(MacroPointAccessoryNotification))]
[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public abstract class MacroPoint
{
    [XmlAttribute("number")]
    [JsonProperty("number", DefaultValueHandling = DefaultValueHandling.Ignore, Order =1)]
    public int Number { get; set; }

    public abstract MacroPointType Type { get; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointAccessoryNotification : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointAccessoryNotification;
    
    [XmlAttribute("function")]
    public FunctionAccessoryNotification Function { get; set; }

    [XmlAttribute("inputNumber")]
    [JsonProperty(DefaultValueHandling = DefaultValueHandling.Ignore)]
    public int InputNumber { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionAccessoryNotification
{
    Okay,
    OkayIfInput0,
    OkayIfInput1
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointCriticalSection : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointCriticalSection;

    [XmlAttribute("function")]
    public FunctionCriticalSection Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionCriticalSection
{
    Begin,
    End
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointServoMoveQuery : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointServoMoveQuery;

    [XmlAttribute("outputNumber")]
    public int OutputNumber { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointDelay : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointDelay;

    [XmlAttribute("delay")]
    public int Delay { get; set; }

    [XmlAttribute("function")]
    public FunctionDelay Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionDelay
{
    Fixed = 0,
    Random = 1
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointFlag : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointFlag;

    [XmlAttribute("flagNumber")]
    public int FlagNumber { get; set; }

    [XmlAttribute("function")]
    public FunctionFlag Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionFlag
{
    Set,
    Reset,
    Query0,
    Query1
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointInput : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointInput;

    [XmlAttribute("inputNumber")]
    [JsonProperty(Order = 2)]
    public int InputNumber { get; set; }

    [XmlAttribute("function")]
    [JsonProperty(Order = 1)]
    public FunctionInput Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionInput
{
    WaitFor0,
    WaitFor1
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointMacro : MacroPoint
{
    public override MacroPointType Type => MacroPointType.MacroPointMacro;

    [XmlAttribute("macroNumber")]
    [JsonProperty(Order = 3)]
    public int MacroNumber { get; set; }

    [XmlAttribute("function")]
    [JsonProperty(Order = 2)]
    public FunctionMacro Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionMacro
{
    Start = 0,
    Stop = 1,
    End = 3
}

[XmlInclude(typeof(MacroPointOutputSwitch))]
[XmlInclude(typeof(MacroPointOutputSwitchPair))]
[XmlInclude(typeof(MacroPointOutputSound))]
[XmlInclude(typeof(MacroPointOutputServo))]
[XmlInclude(typeof(MacroPointOutputMotor))]
[XmlInclude(typeof(MacroPointOutputLight))]
[XmlInclude(typeof(MacroPointOutputBacklight))]
[XmlInclude(typeof(MacroPointOutputAnalog))]
[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public abstract class MacroPointOutput : MacroPoint
{
    [XmlAttribute("delay")]
    [JsonProperty(Order = 1)]
    public int Delay { get; set; }

    [XmlAttribute("outputNumber")]
    [JsonProperty(Order = 5)]
    public int OutputNumber { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputAnalog : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputAnalog;
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputBacklight : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputBacklight;

    [XmlAttribute("brightness")]
    public int Brightness { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputLight : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputLight;
    
    [XmlAttribute("function")]
    [JsonProperty(Order = 2)]
    public FunctionOutputLight Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputSwitchPair : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputSwitchPair;
    
    [XmlAttribute("function")]
    public FunctionOutputSwitch Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionOutputLight
{
    TurnOff,
    TurnOn,
    DimDown,
    DimUp,
    NeonFlicker,
    BlinkA,
    BlinkB,
    FlashA,
    FlashB,
    DoubleFlash
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputMotor : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputMotor;

    [XmlAttribute("direction")]
    public DirectionType Direction { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum DirectionType
{
    Forward,
    Backward,
    Unknown
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputServo : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputServo;
    
    [XmlAttribute("position")]
    public int Position { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputSound : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputSound;
    
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class MacroPointOutputSwitch : MacroPointOutput
{
    public override MacroPointType Type => MacroPointType.MacroPointOutputSwitch;
    
    [XmlAttribute("function")]
    [JsonProperty(Order = 2)]
    public FunctionOutputSwitch Function { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
[JsonConverter(typeof(StringEnumConverter))]
public enum FunctionOutputSwitch
{
    On,
    Off
}