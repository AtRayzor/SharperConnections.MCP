using System.Net.Http.Headers;
using System.Net.Http.Json;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Protocol;

namespace SearchMcp.Endpoints.IntegrationTests;

public class ListToolsTests
{
    [Fact]
    public async Task ListTools_Returns()
    {
        
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json")
        );
        client.DefaultRequestHeaders.Accept.Add(
            new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue(
                "text/event-stream"
            )
        );
        var rcp = new JsonRpcRequest { Method = "tools/list" };

        var response = await client.PostAsJsonAsync(
            "/mcp",
            rcp,
            TestContext.Current.CancellationToken
        );

        ((int)response.StatusCode).Should().BeLessThan(300);
    }
}