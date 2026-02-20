using System;
using System.Diagnostics;
using System.Globalization;
using System.Xml.Serialization;
using Newtonsoft.Json;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Common;

/// <summary>
/// Class representing value calculation object
/// </summary>
[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "ValueCalculationType")]
[XmlRoot("valueCalculation", Namespace = Namespaces.CommonTypesNamespaceUrl, IsNullable = false)]
public class ValueCalculation
{
    [XmlAttribute("unit")]
    [JsonIgnore]
    public string UnitString
    {
        get => Unit?.ToString() ?? "-";
        set
        {
            if (string.IsNullOrEmpty(value))
            {
                Unit = null;
                return;
            }

            Unit = XmlObjectUtils.GetEnumValue(value, UnitType.Unknown);
        }
    }

    [XmlIgnore]
    public UnitType? Unit
    {
        get;
        set;
    }

    [XmlIgnore]
    public int Digits { get; set; }

    [XmlAttribute("digits")]
    [JsonIgnore]
    public string DigitsValue
    {
        get => Digits == 0 ? null : Digits.ToString(CultureInfo.CurrentCulture);
        set => Digits = int.Parse(value, CultureInfo.CurrentCulture);
    }

    [XmlElement("item")]
    public ValueCalculationItem[] Items { get; set; }

    [XmlElement("specialValue")]
    public SpecialValue[] SpecialValues { get; set; }
}