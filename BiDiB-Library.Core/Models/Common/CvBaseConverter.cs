using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;

namespace org.bidib.Net.Core.Models.Common;

public class CvBaseConverter : JsonConverter
{
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        var obj = JObject.Load(reader);
        var number = obj.GetValue("number", StringComparison.InvariantCultureIgnoreCase);
        CvBase item = number?.Value<int?>() != null ? new Cv() : new CvGroup();
        serializer.Populate(obj.CreateReader(), item);
        return item;
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException($"{nameof(CvBaseConverter)} does not support writing JSON.");
    }

    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override bool CanWrite => false;
}
