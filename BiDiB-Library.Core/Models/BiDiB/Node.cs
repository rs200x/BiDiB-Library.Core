using System;
using System.Collections;
using System.Xml.Serialization;
using Newtonsoft.Json;
using org.bidib.Net.Core.Models.BiDiB.Extensions;
using NJsonIgnore = Newtonsoft.Json.JsonIgnoreAttribute;

namespace org.bidib.Net.Core.Models.BiDiB;

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Nodes
{
    [XmlElement("node")]
    public Node[] Items { get; set; }
}

[Serializable]
[XmlType(Namespace = Namespaces.BiDiB21NamespaceUrl)]
public class Node : ModelBase
{
    private int numberOfProductIdBits;
    private long uniqueId;
    private string userName;
    private Accessory[] accessories;
    private Feature[] features;

    protected Node()
    {
        Address = [0];
        UniqueIdBytes = new byte[7];
        NumberOfProductIdBits = 16;
    }

    #region properties defined by BiDiB.xsd

    [XmlArray("features")]
    [XmlArrayItem("feature", IsNullable = false)]
    [JsonProperty(Order = 21)]
    public Feature[] Features
    {
        get => features;
        set { Set(() => Features, ref features, value); }
    }

    [XmlArray("ports")]
    [XmlArrayItem("port", IsNullable = false)]
    [JsonConverter(typeof(PortConverter))]
    [JsonProperty(Order = 26)]
    public Port[] Ports { get; set; }

    [XmlArray("feedbackPorts")]
    [XmlArrayItem("feedbackPort", IsNullable = false)]
    [JsonProperty(Order = 23)]
    public FeedbackPort[] FeedbackPorts { get; set; }

    [XmlArray("macros")]
    [XmlArrayItem("macro", IsNullable = false)]
    [JsonProperty(Order = 25)]
    public Macro[] Macros { get; set; }

    [XmlArray("accessories")]
    [XmlArrayItem("accessory", IsNullable = false)]
    [JsonProperty(Order = 19)]
    public Accessory[] Accessories
    {
        get => accessories;
        set { Set(() => Accessories, ref accessories, value); }
    }
    
    [XmlArray("configurationVariables")]
    [XmlArrayItem("configurationVariable")]
    [JsonProperty(Order = 20)]
    public ConfigurationVariable[] ConfigurationVariables { get; set; }

    [XmlArray("flags")]
    [XmlArrayItem("flag")]
    [JsonProperty(Order = 24)]
    public Flag[] Flags { get; set; }

    [XmlAttribute("manufacturerId")]
    [JsonProperty(Order = 4)]
    public int ManufacturerId { get; set; }

    [XmlAttribute("productId")]
    [JsonProperty(Order = 5)]
    public int ProductId { get; set; }

    [XmlAttribute("userName")]
    [JsonProperty(Order = 7)]
    public string UserName
    {
        get => userName;
        set { Set(() => UserName, ref userName, value); }
    }

    [XmlAttribute("productName")]
    [JsonProperty(Order = 6)]
    public string ProductName { get; set; }

    [XmlAttribute("vidPid")]
    [JsonProperty(Order = 11)]
    public string VidPid { get; set; }

    [XmlAttribute("firmwareRelease")]
    [JsonProperty(Order = 9)]
    public string FirmwareRelease { get; set; }

    [XmlAttribute("protocol")]
    [JsonProperty(Order = 8)]
    public string Protocol { get; set; }

    [XmlAttribute("numberOfProductIdBits")]
    [JsonProperty(Order = 99)]
    public int NumberOfProductIdBits
    {
        get => numberOfProductIdBits;
        set
        {
            Set(() => NumberOfProductIdBits, ref numberOfProductIdBits, value);
            UpdateNodeInfo();
        }
    }

    [XmlAttribute("uniqueId")]
    [JsonProperty(Order = 3)]
    public long UniqueId
    {
        get => uniqueId;
        set
        {
            Set(() => UniqueId, ref uniqueId, value);
            UpdateNodeInfo();
        }
    }

    #endregion

    #region additional properties

    /// <summary>
    /// Gets or sets the unique id bytes
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public byte[] UniqueIdBytes { get; set; }

    /// <summary>
    /// Gets or sets the address bytes
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public byte[] Address { get; set; }

    /// <summary>
    /// This is a bit field, which indicates the class of this node.
    /// This bit field is a quick reference for the host which shows the available features on this specific node. 
    /// If a node has implemented commands of a particular class, the appropriate class bit must be set too. 
    /// A node can also belong to several classes at once.
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public byte ClassId { get; set; }

    /// <summary>
    /// ClassID Extension; this byte is reserved and must be coded with 0.
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public byte ClassIdExtended { get; set; }

    /// <summary>
    /// Indicates if node contains switching functions, e.g. light control
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasSwitchFunctions => (ClassId & 1) == 1;

    /// <summary>
    /// Indicates if node contains booster functions
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasBoosterFunctions => (ClassId & 2) == 2;

    /// <summary>
    /// Indicates if node contains accessory functions
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasAccessoryFunctions => (ClassId & 4) == 4;

    /// <summary>
    /// Indicates if node contains DCC signal generator for programming
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasCommandStationProgrammingFunctions => (ClassId & 8) == 8;

    /// <summary>
    /// Indicates if node contains DCC signal generator for driving, switching
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasCommandStationFunctions => (ClassId & 16) == 16;

    /// <summary>
    /// Indicates if node contains guest functions
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasGuestFunctions => (ClassId & 32) == 32;

    /// <summary>
    /// Indicates if node contains occupancy detection functions
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasFeedbackFunctions => (ClassId & 64) == 64;

    /// <summary>
    /// Indicates if node contains sub-nodes (is an interface itself)
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasSubNodesFunctions => (ClassId & 128) == 128;

    /// <summary>
    /// Indicates if node contains position detection functions
    /// </summary>
    [XmlIgnore]
    [System.Text.Json.Serialization.JsonIgnore]
    [NJsonIgnore]
    public bool HasPositionFunctions => ProductId == 32770; // currently only supported by RF Basis Node

    #endregion

    #region internal methods

    private void UpdateNodeInfo()
    {
        UniqueIdBytes = this.GetUniqueIdBytes();

        ClassId = UniqueIdBytes[0];
        ClassIdExtended = UniqueIdBytes[1];
        ManufacturerId = UniqueIdBytes[2];

        var pidBits = new BitArray([UniqueIdBytes[3], UniqueIdBytes[4], UniqueIdBytes[5], UniqueIdBytes[6]]);

        var newPid = 0;

        for (var i = 0; i < NumberOfProductIdBits; i++)
        {
            if (pidBits[i])
            {
                newPid += Convert.ToInt32(Math.Pow(2, i));
            }
        }

        ProductId = newPid;

        OnUpdateNodeInfo(UniqueIdBytes);
    }

    protected virtual void OnUpdateNodeInfo(byte[] uniqueIdBytes) { }

    #endregion
}