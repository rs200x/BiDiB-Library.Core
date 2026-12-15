using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace org.bidib.Net.Core.Models.BiDiB;

public class ConfigXConverter : JsonConverter
{
    public override bool CanConvert(Type objectType) => true;

    public override bool CanWrite => false;

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return null;
        }

        List<ConfigX> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var item = CreateItem(obj);
            if (item == null)
            {
                continue;
            }

            ArgumentNullException.ThrowIfNull(serializer);
            serializer.Populate(obj.CreateReader(), item);
            if (item.Documentation is { Length: 0 })
            {
                item.Documentation = null;
            }
            items.Add(item);
        }

        return items.Count > 0 ? items.ToArray() : null;
    }

    private static ConfigX CreateItem(JObject obj)
    {
        var typeToken = obj.GetValue("type", StringComparison.OrdinalIgnoreCase)?.Value<string>();
        if (!string.IsNullOrEmpty(typeToken))
        {
            return typeToken switch
            {
                nameof(ConfigX8) => new ConfigX8(),
                nameof(ConfigX16) => new ConfigX16(),
                nameof(ConfigX24) => new ConfigX24(),
                _ => null
            };
        }

        // BiDiB MSG_LC_CONFIGX parameter IDs encode bit width: 0..63 = 8-bit, 64..127 = 16-bit, 128..255 = 24-bit
        var codeIdToken = obj.GetValue("configXCodeId", StringComparison.OrdinalIgnoreCase);
        if (codeIdToken?.Type != JTokenType.Integer)
        {
            return null;
        }

        var codeId = codeIdToken.Value<int>();
        return codeId switch
        {
            < 64 => new ConfigX8(),
            < 128 => new ConfigX16(),
            _ => new ConfigX24()
        };
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException($"{nameof(ConfigXConverter)} does not support writing JSON.");
    }
}