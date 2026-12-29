using System.Xml.Serialization;

namespace org.bidib.Net.Core.Models;

public class CvBase<TValue> : ModelBase
{
    [XmlIgnore]
    public TValue Value
    {
        get; set => Set(() => Value, ref field, value);
    }

    [XmlIgnore]
    public TValue NewValue
    {
        get; set => Set(() => NewValue, ref field, value);
    }
}