using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;

namespace org.bidib.Net.Core.Models.Common;

[JsonConverter(typeof(StringEnumConverter), converterParameters: typeof(CamelCaseNamingStrategy))]
public enum CvItemType
{
    Bit = 0,
    BitSelection = 1,
    Group = 2,
    Partial = 3
}