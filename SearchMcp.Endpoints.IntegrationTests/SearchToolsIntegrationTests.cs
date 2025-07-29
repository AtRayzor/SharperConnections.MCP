using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Protocol;

namespace SearchMcp.Endpoints.IntegrationTests;

public class SearchToolsIntegrationTests
{
    [Fact]
    public async Task CallSearchTools()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
                "application/json"
            )
        );
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
                "text/event-stream"
            )
        );

        var @params =
            JsonSerializer.Serialize(
                new
                {
                    Name = "search", 
                    Arguments = new { Query = "linux", PageCount = 2 }
                },
                options: JsonSerializerOptions.Web
            );

        var rcp = new JsonRpcRequest
            { Method = "tools/call", Params = JsonNode.Parse(@params) };

        var result = await client.PostAsJsonAsync(
            "/mcp",
            rcp,
            TestContext.Current.CancellationToken
        );

        result.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}