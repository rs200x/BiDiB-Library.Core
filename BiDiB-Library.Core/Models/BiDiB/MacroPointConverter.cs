using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using org.bidib.Net.Core.Enumerations;

namespace org.bidib.Net.Core.Models.BiDiB;

public class MacroPointConverter : JsonConverter
{
    public override bool CanConvert(Type objectType)
    {
        return true;
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return Array.Empty<MacroPoint>();
        }

        List<MacroPoint> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var type = obj.GetValue("type", StringComparison.InvariantCultureIgnoreCase);

            if(type == null)
            {
                continue;
            }

            var typeValue = (MacroPointType) type.Value<int>();

            var item = GetItem(typeValue);

            serializer.Populate(obj.CreateReader(), item);
            items.Add(item);
        }

        return items.ToArray();
    }

    private static MacroPoint GetItem(MacroPointType typeValue)
    {
        return typeValue switch
        {
            MacroPointType.MacroPointAccessoryNotification => new MacroPointAccessoryNotification(),
            MacroPointType.MacroPointCriticalSection => new MacroPointCriticalSection(),
            MacroPointType.MacroPointServoMoveQuery => new MacroPointServoMoveQuery(),
            MacroPointType.MacroPointDelay => new MacroPointDelay(),
            MacroPointType.MacroPointFlag => new MacroPointFlag(),
            MacroPointType.MacroPointInput => new MacroPointInput(),
            MacroPointType.MacroPointMacro => new MacroPointMacro(),
            MacroPointType.MacroPointOutputAnalog => new MacroPointOutputAnalog(),
            MacroPointType.MacroPointOutputBacklight => new MacroPointOutputBacklight(),
            MacroPointType.MacroPointOutputLight => new MacroPointOutputLight(),
            MacroPointType.MacroPointOutputSwitchPair => new MacroPointOutputSwitchPair(),
            MacroPointType.MacroPointOutputMotor => new MacroPointOutputMotor(),
            MacroPointType.MacroPointOutputServo => new MacroPointOutputServo(),
            MacroPointType.MacroPointOutputSound => new MacroPointOutputSound(),
            MacroPointType.MacroPointOutputSwitch => new MacroPointOutputSwitch(),
            _ => null
        };
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException($"{nameof(MacroPointConverter)} does not support writing JSON.");
    }

    public override bool CanWrite => false;
}
