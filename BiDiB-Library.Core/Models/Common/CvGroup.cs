using System;
using System.Diagnostics;
using System.Xml.Serialization;
using Newtonsoft.Json;
using org.bidib.Net.Core.Utils;

namespace org.bidib.Net.Core.Models.Common;

[Serializable]
[DebuggerStepThrough]
[XmlType(Namespace = Namespaces.CommonTypesNamespaceUrl, TypeName = "CVGroupType")]
public class CvGroup : CvBase
{
    [XmlElement("conditions")]
    public Conditions Conditions { get; set; }

    [XmlElement("cv")]
    public Cv[] Cvs { get; set; }

    [XmlAttribute("type")]
    public CvGroupType Type { get; set; }

    [XmlAttribute("stringEncoding")]
    public string StringEncoding { get; set; }

    [XmlAttribute("options")]
    [JsonIgnore]
    public string OptionsString
    {
        get => Options.ToString();
        set {
            if (string.IsNullOrEmpty(value))
            {
                Options = null;
                return;
            }

            Options = XmlObjectUtils.GetEnumValue(value, CvGroupTypeOptions.Unknown);
        }
    }

    [XmlIgnore]
    public CvGroupTypeOptions? Options { get; set; }

    [XmlIgnore]
    [JsonIgnore]
    public string TypeShortName
    {
        get
        {
            switch (Type)
            {
                case CvGroupType.DccLongAddr:
                    return "DLA";
                case CvGroupType.DccSpeedCurve:
                    return "DSC";
                case CvGroupType.DccAccAddr:
                    return "DAA";
                case CvGroupType.DccAddrRg:
                    return "DAR";
                case CvGroupType.Int:
                    return "INT";
                case CvGroupType.Long:
                    return "LNG";
                case CvGroupType.String:
                    return "STR";
                case CvGroupType.Matrix:
                    return "MTX";
                case CvGroupType.DccLongConsist:
                    return "DLC";
                case CvGroupType.RgbColor:
                    return "RGB";
                case CvGroupType.CentesimalInt:
                    return "CET";
                default:
                    return "CVG";
            }
        }
    }
}