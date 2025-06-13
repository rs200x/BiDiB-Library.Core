using System;
using System.Diagnostics;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Class representing single item of value calculation
/// </summary>
[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "ItemType")]
public class ValueCalculationItem
{
    [XmlElement("item")]
    public ValueCalculationItem[] Items { get; set; }

    [XmlAttribute("type")]
    public ValueCalculationItemType Type { get; set; }

    [XmlAttribute("value")]
    public string Value { get; set; }

    [XmlElement("number", IsNullable = true)]
    public ushort? Number { get; set; }

    [XmlElement("indexLow", IsNullable = true)]
    public byte? IndexLow { get; set; }

    [XmlElement("indexHigh", IsNullable = true)]
    public byte? IndexHigh { get; set; }
}