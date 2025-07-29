#!/usr/bin/dotnet run

#:property Nullable = enable
//#:property TreatWarningsAsErrors = true
#:property LangVersion = preview
#:package ModelContextProtocol@0.3.0-preview.3
#:package Microsoft.Extensions.Logging@10.0.0-preview.6.25358.103 
#:package Microsoft.Extensions.Logging.Console@10.0.0-preview.6.25358.103 

using System.Runtime.CompilerServices;
using ModelContextProtocol;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using ModelContextProtocol.Server;


using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Text;
using System.Net;
using System.Text.RegularExpressions;
using System.Text.Json;

var loggerFactory = LoggerFactory.Create(builder =>
{
    builder.AddSimpleConsole();
    builder.SetMinimumLevel(LogLevel.Trace);
});


/*var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
{
    Name = "Server",
    Command = "dotnet",
    Arguments = ["run", "--project", "/home/tim/Development/Test/MCP/McpServer/McpServer" ]
});*/


var httpClient = new HttpClient();


var initializeResponse = await httpClient.SendAsync(Requests.Post("initialize"));
initializeResponse.EnsureSuccessStatusCode();

using var stream = await initializeResponse.Content.ReadAsStreamAsync();
using var reader = new StreamReader(stream);

if (await Readers.ReadResponseStream(reader) is not [var initialResponse, ..])
{
    return;
}

Console.WriteLine(initialResponse.Id);



// Print the list of tools available from the server.
Console.ForegroundColor = ConsoleColor.Blue;
Console.WriteLine("Listing tools.");
Console.ResetColor();
var resourcesResponse = await httpClient.SendAsync(Requests.Post("resources/list"));
resourcesResponse.EnsureSuccessStatusCode();

using var resourcesStream = await resourcesResponse.Content.ReadAsStreamAsync();
using var resourcesReader = new StreamReader(resourcesStream);

if (
    await Readers.ReadResponseStream(resourcesReader) is not [var resourceResponse]
    || resourceResponse.Result?.AsObject().SingleOrDefault(x => x.Key is "resources") is not { Value: {} resNode }
    || resNode
        .Deserialize(
            jsonTypeInfo: McpJsonContext.Default.ListResource
        ) is not { } resourcesList
)
{
    return;
}


foreach (var resource in resourcesList)
{
    Console.WriteLine($"{resource.Name}, {resource.Uri}");
}


static class Requests
{
    public static HttpRequestMessage Post(string method)
    {
        var body = new JsonRpcRequest { Method = method };
        var content = JsonContent.Create(body, McpJsonContext.Default.JsonRpcRequest);

        return new HttpRequestMessage
        {
            RequestUri = new Uri("http://localhost:5232/mcp"),
            Headers =
            {
                {"Accept", ["application/json", "text/event-stream"]},
            },
            Method = HttpMethod.Post,
            Content = content
        };
    }
}


static partial class Readers
{
    public static async Task<IReadOnlyList<JsonRpcResponse>?> ReadResponseStream(StreamReader reader)
    {
        List<JsonRpcResponse>? responses = null;

        while (await reader.ReadLineAsync() is { } line)
        {
            Console.WriteLine(line);

            if (
                line is not { Length: > 0 }
                || DataRegex.Match(line).Groups["json"]
                    is not { Value: { Length: > 0 } jsonData }
            )
            {
                continue;
            }

            Console.WriteLine(jsonData);

            responses ??= [];

            try
            {
                if (
    JsonSerializer
    .Deserialize(
        jsonData,
        jsonTypeInfo: McpJsonContext.Default.JsonRpcResponse
    ) is not { } response
)
                {
                    continue;
                }

                responses.Add(response);
            }
            catch (JsonException)
            {

                Console.WriteLine(jsonData);
                return null;
            }


        }

        return responses;
    }

    [GeneratedRegex(@"data:\s*(?<json>{.*})")]
    private static partial Regex DataRegex { get; }
}

[JsonSerializable(typeof(JsonRpcResponse))]
[JsonSerializable(typeof(JsonRpcError))]
[JsonSerializable(typeof(JsonRpcRequest))]
[JsonSerializable(typeof(McpClientTool))]
[JsonSerializable(typeof(IAsyncEnumerable<McpClientTool>))]
[JsonSerializable(typeof(McpClientResource))]
[JsonSerializable(typeof(List<Resource>))]
public partial class McpJsonContext : JsonSerializerContext;