using System.Net;
using AwesomeAssertions;
using ModelContextProtocol.Protocol;

namespace SearchMcp.Endpoints.IntegrationTests;

internal static class Verifiers
{
    public static async Task VerifyInitialization(string id, HttpClient client)
    {
        
        var (initializationStatus, initializationResponse) =
            await client.PostMcpRequestAsync(
                "initialize",
                id: id,
                ct: TestContext.Current.CancellationToken
            );

        initializationStatus.Should().Be(HttpStatusCode.OK);
        initializationResponse
            .Should()
            .Satisfy<JsonRpcResponse>(r =>
                {
                    r.Id.Id.Should().Be(id);
                    r.JsonRpc.Should().Be("2.0");
                }
            );
    }
}