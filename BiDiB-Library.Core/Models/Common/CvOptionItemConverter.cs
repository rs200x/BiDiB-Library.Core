using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using org.bidib.Net.Core.Models.Common;
using org.bidib.Net.Core.Models.VendorCv;
using System;
using System.Collections.Generic;

namespace org.bidib.Net.DecoderDB.Models.Firmware;

internal class CvOptionItemConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {

        if (reader.TokenType != JsonToken.StartArray)
        {
            return Array.Empty<object>();
        }

        List<object> items = [];
        while (reader.Read())
        {
            if (reader.TokenType == JsonToken.EndArray)
            {
                break;
            }

            JObject obj = JObject.Load(reader);
            var number = obj.GetValue("number");
            var description = obj.GetValue("description");
            var options = obj.GetValue("options");
            var type = obj.GetValue("type");
            var item = default(object);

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
        throw new NotImplementedException();
    }

    public override bool CanWrite => false;
}
