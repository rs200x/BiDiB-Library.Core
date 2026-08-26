using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class PortConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return Array.Empty<Port>();
        }

        List<Port> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var type = obj.GetValue("type", StringComparison.InvariantCultureIgnoreCase);
            Port item;

            if (type == null)
            {
                continue;
            }

            var typeValue = (NodePortType)type.Value<int>();

            switch (typeValue)
            {
                case NodePortType.OutputMotor:
                {
                    item = new OutputMotor();
                    break;
                }
                case NodePortType.OutputServo:
                {
                    item = new OutputServo();
                    break;
                }
                case NodePortType.OutputSound:
                {
                    item = new OutputSound();
                    break;
                }
                case NodePortType.OutputSwitch:
                {
                    item = new OutputSwitch();
                    break;
                }
                case NodePortType.OutputSwitchPair:
                {
                    item = new OutputSwitchPair();
                    break;
                }

                case NodePortType.InputKey:
                {
                    item = new InputKey();
                    break;
                }
                case NodePortType.OutputAnalog:
                {
                    item = new OutputAnalog();
                    break;
                }
                case NodePortType.OutputBacklight:
                {
                    item = new OutputBacklight();
                    break;
                }
                case NodePortType.OutputLight:
                {
                    item = new OutputLight();
                    break;
                }
                case NodePortType.Unknown:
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
        throw new NotSupportedException($"{nameof(PortConverter)} does not support writing JSON.");
    }

    public override bool CanWrite => false;
}