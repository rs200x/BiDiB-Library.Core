using System;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models.NodeFirmware;

[Serializable]
[XmlType(Namespace = Namespaces.FirmwareNamespaceUrl)]
public class DeviceNode : Node
{
    [XmlElement("CvFilename")]
    public string CvFilename { get; set; }

    [XmlAttribute("VID")]
    public int ManufacturerId { get; set; }
        
    [XmlAttribute("EVID")]
    public int ExtendedManufacturerId { get; set; }

    [XmlAttribute("PID")]
    public int ProductId { get; set; }

    [XmlArray("NodeImages")]
    [XmlArrayItem("Image")]
    public Image[] Images { get; set; }
        
    [XmlArray("DefaultLabels")]
    [XmlArrayItem("DefaultLabelsFile")]
    public DefaultLabelFile[] DefaultLabelFiles { get; set; }

    public override string ToString()
    {
        return $"{ManufacturerId}_{ExtendedManufacturerId}-{ProductId}";
    }
}