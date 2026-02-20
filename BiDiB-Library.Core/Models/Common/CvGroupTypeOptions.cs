using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Enum for option values of CvGroup
/// </summary>
[Serializable]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "CVGroupTypeOptions")]
[JsonConverter(typeof(StringEnumConverter), converterParameters: typeof(CamelCaseNamingStrategy))]
public enum CvGroupTypeOptions
{
    Unknown,

    [XmlEnum("bitList")]
    BitList,

    [XmlEnum("bitListSort")]
    BitListSort,

    [XmlEnum("greater")]
    Greater,

    [XmlEnum("greaterEqual")]
    GreaterEqual,

    [XmlEnum("less")]
    Less,

    [XmlEnum("lessEqual")]
    LessEqual,

    [XmlEnum("switchRowCol")]
    SwitchRowCol,

    [XmlEnum("reverseRow")]
    ReverseRow,

    [XmlEnum("reverseCol")]
    ReverseCol,
}