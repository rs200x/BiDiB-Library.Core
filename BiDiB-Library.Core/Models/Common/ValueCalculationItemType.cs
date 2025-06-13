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
    Self,

    [XmlEnum("operator")]
    Operator,

    [XmlEnum("constant")]
    Constant,

    [XmlEnum("cv")]
    CvValue,

    [XmlEnum("bracket")]
    Bracket
}