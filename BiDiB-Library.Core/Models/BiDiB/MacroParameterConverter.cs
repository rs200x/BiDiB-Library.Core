using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class MacroParameterConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return Array.Empty<MacroParameter>();
        }

        List<MacroParameter> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var type = obj.GetValue("type", StringComparison.InvariantCultureIgnoreCase);
            MacroParameter item;

            if(type == null)
            {
                continue;
            }

            var typeValue = (MacroParameterType) type.Value<int>();

            switch (typeValue)
            {
                case MacroParameterType.MACRO_PARA_REPEAT:
                    {
                        item = new MacroParameterRepeat();
                        break;
                    }
                case MacroParameterType.MACRO_PARA_SLOWDOWN:
                    {
                        item = new MacroParameterSlowdown();
                        break;
                    }
                case MacroParameterType.MACRO_PARA_START_CLK:
                    {
                        item = new MacroParameterClockStart();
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
        throw new NotSupportedException($"{nameof(MacroParameterConverter)} does not support writing JSON.");
    }

    public override bool CanWrite => false;
}
