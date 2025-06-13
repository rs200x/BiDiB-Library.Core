using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using System;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.Common;

[Serializable]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "CVModeType")]
[JsonConverter(typeof(StringEnumConverter), converterParameters: typeof(CamelCaseNamingStrategy))]
public enum CvMode
{
    [XmlEnum("rw")]
    [EnumMember(Value = "rw")]
    ReadWrite,
    [XmlEnum("ro")]
    [EnumMember(Value = "ro")]
    ReadOnly,
    [XmlEnum("wo")]
    [EnumMember(Value = "wo")]
    WriteOnly
}