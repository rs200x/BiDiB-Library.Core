using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Enum defining value calculation type
/// </summary>
[Serializable]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "ValueCalculationItemType")]
[JsonConverter(typeof(StringEnumConverter), converterParameters: typeof(CamelCaseNamingStrategy))]
public enum ValueCalculationItemType
{
    [XmlEnum("self")]
    //[EnumMember(Value = "self")]
    Self,

    [XmlEnum("operator")]
    //[EnumMember(Value = "operator")]
    Operator,

    [XmlEnum("constant")]
    //[EnumMember(Value = "constant")]
    Constant,

    [XmlEnum("cv")]
    //[EnumMember(Value = "cv")]
    CvValue,

    [XmlEnum("bracket")]
    //[EnumMember(Value = "bracket")]
    Bracket
}