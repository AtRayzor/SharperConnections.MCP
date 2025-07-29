using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Protocol;

namespace SearchMcp.Endpoints.IntegrationTests;

public class SiteContentToolsTests
{
    [Fact]
    public async Task InitializeContentRequest_Returns200()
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
                    Name = "initialize_content_request",
                    Arguments = new
                    {
                        Url = "https://www.google.com",
                        ChunkSize = 1000,
                        OverlapSize = 50
                    }
                },
                options: JsonSerializerOptions.Web
            );

        var rcp = new JsonRpcRequest
            {
                Method = "tools/call", 
                Params = JsonNode.Parse(@params)
            };

        var response = await client.PostAsJsonAsync(
            "/mcp",
            rcp,
            TestContext.Current.CancellationToken
        );

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}