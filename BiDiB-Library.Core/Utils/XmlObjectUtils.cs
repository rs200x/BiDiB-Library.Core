using System;
using System.IO;
using System.Reflection;
using System.Xml.Serialization;

namespace org.bidib.Net.Core.Utils;

public static class XmlObjectUtils
{
    public static T Clone<T>(this T item) where T : class
    {
        var serializer = new XmlSerializer(typeof(T));
        var stream = new MemoryStream();
        serializer.Serialize(stream, item);
        stream.Seek(0, SeekOrigin.Begin);
        return serializer.Deserialize(stream) as T;
    }

    public static T GetEnumValue<T>(string value, T defaultValue) where T : struct
    {
        var parsed = Enum.TryParse(value, true, out T result);
        if (parsed)
        {
            return result;
        }

        var fromAttribute = Array.Find(typeof(T).GetFields(), f =>
                f.GetCustomAttribute<XmlEnumAttribute>()?.Name == value)?
            .GetValue(null);

        return fromAttribute != null ? (T)fromAttribute: defaultValue;

    }
}