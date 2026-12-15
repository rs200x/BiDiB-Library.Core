using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace org.bidib.Net.Core.Models.BiDiB;

[XmlInclude(typeof(ConfigX8))]
[XmlInclude(typeof(ConfigX16))]
[XmlInclude(typeof(ConfigX24))]
[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public abstract class ConfigX
{
    [XmlElement("documentation")]
    public Documentation[] Documentation { get; set; }

    [XmlAttribute("configXCodeId")]
    public int ConfigXCodeId { get; set; }

    [XmlAttribute("name")]
    public string Name { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class ConfigX8 : ConfigX
{
    [XmlAttribute("value")]
    public int Value { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class ConfigX16 : ConfigX
{
    [XmlAttribute("value")]
    public int Value { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class ConfigX24 : ConfigX
{
    [XmlAttribute("value")]
    public int Value { get; set; }
}
