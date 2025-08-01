using System.Runtime.InteropServices.Marshalling;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using System.Text.RegularExpressions;
using static SearchMcp.Core.Utils.StringUtils;

namespace SearchMcp.Core.Utils;

public static class JsonSerializerExtensions
{
    extension(JsonSerializer)
    {
        public static T? DeserializerNormalized<T>(string content)
        {
            return JsonSerializer.Deserialize<T>(Normalize(content));
        }

        public static T? DeserializerNormalized<T>(
            string content,
            JsonTypeInfo<T> jsonTypeInfo
        )
        {
            return JsonSerializer.Deserialize(Normalize(content), jsonTypeInfo);
        }
    }

    private static string Normalize(string content)
    {
        var trimmed = Trim(content, '\"');
        var unescaped = Regex.Unescape(trimmed);

        return unescaped;
    }

}