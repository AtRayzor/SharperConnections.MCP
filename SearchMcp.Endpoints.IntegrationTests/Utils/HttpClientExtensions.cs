using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using ModelContextProtocol.Protocol;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace SearchMcp.Endpoints.IntegrationTests;

internal static partial class HttpClientExtensions
{
    private const string Url = "/mcp";

    extension(HttpClient client)
    {
        public async Task<(HttpStatusCode, object?)> PostMcpRequestAsync(
            string method,
            string? id = null,
            string? name = null,
            object? arguments = null,
            string? version = null,
            CancellationToken ct = default
        )
        {
            TryAddAcceptHeader(client.DefaultRequestHeaders.Accept, "application/json");
            TryAddAcceptHeader(client.DefaultRequestHeaders.Accept, "text/event-stream");

            object? paramsObj = (name, arguments) switch
            {
                (not null, null) => new { Name = name },
                (null, not null) => new { Arguments = arguments },
                (not null, not null) => new { Name = name, Arguments = arguments },
                _ => null
            };

            var @params = paramsObj is not null
                ? JsonNode.Parse(
                    JsonSerializer.Serialize(paramsObj, JsonSerializerOptions.Web)
                )
                : null;

            var requestId = id ?? "";

            var request = new JsonRpcRequest
            {
                Method = method,
                Id = new RequestId(requestId),
                JsonRpc = version ?? "2.0",
                Params = @params
            };

            var response = await client.PostAsJsonAsync(Url, request, ct);

            if (response.Content.Headers.ContentType is not { MediaType: { } mediaType })
            {
                return (response.StatusCode, null);
            }

            var deserialized = await DeserializerResponseContent(
                mediaType,
                response.Content,
                ct
            );

            return (response.StatusCode, deserialized);
        }
    }

    private static async Task<object?> DeserializerResponseContent(
        string mediaType,
        HttpContent content,
        CancellationToken ct
    )
    {
        var contentText = await content.ReadAsStringAsync(ct);

        var json = mediaType switch
        {
            "application/json" => contentText,
            "text/event-stream" => ExtractJsonFromEventStream(contentText),
            _ => null
        };

        if (json is null)
        {
            return null;
        }

        if (TryDeserializeTo<JsonRpcResponse>(json, out var rpcResponse))
        {
            return rpcResponse;
        }

        return TryDeserializeTo<JsonRpcError>(json, out var error) ? error : null;
    }

    private static bool TryDeserializeTo<T>(
        string json,
        [MaybeNullWhen(returnValue: false)] out T deserialized
    )
        where T : class
    {
        try
        {
            deserialized = JsonSerializer.Deserialize<T>(json);

            return deserialized is not null;
        }
        catch (Exception)
        {
            deserialized = null;

            return false;
        }
    }

    private static string? ExtractJsonFromEventStream(string content)
    {
        return GeneratedRegexes.JsonDataRegex.Match(content).Groups["json"]
            is not { Value: { } json }
            ? null
            : json;
    }

    private static bool TryAddAcceptHeader(
        HttpHeaderValueCollection<MediaTypeWithQualityHeaderValue> accept,
        string mediaType
    )
    {
        if (accept.Any(h => h.MediaType == mediaType))
        {
            return false;
        }

        accept.Add(new MediaTypeWithQualityHeaderValue(mediaType));

        return true;
    }

    private static partial class GeneratedRegexes
    {
        [GeneratedRegex(@".*data:\s*(?<json>\{.*\}).*")]
        public static partial Regex JsonDataRegex { get; }
    }
}