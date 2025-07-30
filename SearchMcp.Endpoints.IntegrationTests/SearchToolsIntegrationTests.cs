using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ModelContextProtocol.Protocol;
using static SearchMcp.Endpoints.IntegrationTests.Verifiers;

namespace SearchMcp.Endpoints.IntegrationTests;

public class SearchToolsIntegrationTests
{
    [Fact]
    public async Task CallSearchTools()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var id = Guid.NewGuid().ToString();
        await VerifyInitialization(id, client);

        var (statusCode, response) = await client.PostMcpRequestAsync(
            "tools/call",
            id: id,
            name: "search",
            arguments: new { Query = "linux", PageCount = 1 },
            ct: TestContext.Current.CancellationToken
        );

        statusCode.Should().Be(HttpStatusCode.OK);

        response
            .Should()
            .BeValidRpcJsonResponse(id);

    }
}