using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace org.bidib.Net.Core.Models.BiDiB;

/// <summary>
/// Base converter for JSON arrays whose elements are polymorphic subtypes of <typeparamref name="TItem"/>.
/// Subclasses implement <see cref="CreateItem"/> to map a discriminator enum value to the correct concrete type.
/// Unknown discriminator values (where <see cref="CreateItem"/> returns <c>null</c>) are silently skipped.
/// Writing is not supported; the default Newtonsoft.Json serialization is used instead.
/// </summary>
public abstract class PolymorphicArrayConverter<TItem, TDiscriminator> : JsonConverter
    where TItem : class
    where TDiscriminator : struct, Enum
{
    public override bool CanConvert(Type objectType) => true;

    public override bool CanWrite => false;

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader is not { TokenType: JsonToken.StartArray })
        {
            return Array.Empty<TItem>();
        }

        List<TItem> items = [];
        while (reader.Read() && reader.TokenType != JsonToken.EndArray)
        {
            var obj = JObject.Load(reader);
            var typeToken = obj.GetValue("type", StringComparison.InvariantCultureIgnoreCase);
            if (typeToken == null)
            {
                continue;
            }

            var tokenValue = typeToken.Value<string>();
            var typeValue = Enum.Parse<TDiscriminator>(tokenValue);
            var item = CreateItem(typeValue);
            if (item == null)
            {
                continue;
            }

            ArgumentNullException.ThrowIfNull(serializer);
            serializer.Populate(obj.CreateReader(), item);
            items.Add(item);
        }

        return items.ToArray();
    }

    protected abstract TItem CreateItem(TDiscriminator typeValue);

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotSupportedException($"{GetType().Name} does not support writing JSON.");
    }
}
