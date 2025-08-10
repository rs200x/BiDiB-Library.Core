using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace org.bidib.Net.Core.Models.Common;

public class CvOptionItemConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return Array.Empty<object>();
        }

        List<object> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var type = obj.GetValue("type", StringComparison.InvariantCultureIgnoreCase);
            object item;

            if(type == null)
            {
                continue;
            }

            var typeValue = type.Value<string>();

            switch (typeValue)
            {
                case "bit":
                    {
                        item = new Bit();
                        break;
                    }
                case "bitSelection":
                    {
                        item = new BitSelection();
                        break;
                    }
                case "group":
                    {
                        item = new Group();
                        break;
                    }
                case "partial":
                    {
                        item = new Partial();
                        break;
                    }
                default:
                    {
                        continue;
                    }
            }

            serializer.Populate(obj.CreateReader(), item);
            items.Add(item);
        }

        return items.ToArray();
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException($"{nameof(CvOptionItemConverter)} does not support writing JSON.");
    }

    public override bool CanWrite => false;
}
