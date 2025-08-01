using System.Net;
using System.Text.Json;
using AwesomeAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Testing.Platform.Services;
using ModelContextProtocol.Protocol;
using SearchMcp.Core;
using SearchMcp.Core.Dtos;
using SearchMcp.Infrastructure.Storage;

namespace SearchMcp.Endpoints.IntegrationTests;

public class SiteContentToolsTests
{
    [Fact]
    public async Task CallSiteConnectionTools_EachReturns200()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var id = Guid.NewGuid().ToString();
        var resourceKey = await InitializeContentRequest_Returns200(id, client);
        await GetContentChunk(id, resourceKey, client);
    }

    [Fact]
    public async Task InitializeContentRequest_StoresKey()
    {
        var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();
        var id = Guid.NewGuid().ToString();
        var store = factory.Services.GetRequiredService<IStore>();

        var resourceKey = await InitializeContentRequest_Returns200(id, client);
        var storedContent =
            await store.GetStringAsync(resourceKey);

        storedContent.Should().NotBeNull();
    }

    private async Task<string> InitializeContentRequest_Returns200(
        string id,
        HttpClient client
    )
    {
        var (statusCode, response) = await client.PostMcpRequestAsync(
            "tools/call",
            id: id,
            name: "initialize_content_request",
            arguments: new
            {
                Url = "https://www.google.com",
                ChunkSize = 1000,
                OverlapSize = 50
            }
        );

        statusCode.Should().Be(HttpStatusCode.OK);
        response.Should().BeValidRpcJsonResponse(id);

        var rpc = (JsonRpcResponse)response;
        var json =
            rpc
                .Result
                ?.AsObject()["content"]
                ?.AsArray()
                .FirstOrDefault()
                ?.AsObject()["text"]
                ?.ToString()
            ?? throw new InvalidOperationException();


        var responseValues = JsonSerializer.Deserialize(
            json,
            jsonTypeInfo: SearchMcpJsonSerializerContext.Default.ChunksInfoDto
        );

        responseValues?.ResourceKey.Should().NotBeEmpty();

        return responseValues!.ResourceKey;
    }

    private async Task GetContentChunk(
        string id,
        string resourceKey,
        HttpClient client
    )
    {
        var (statusCode, response) = await client.PostMcpRequestAsync(
            "tools/call",
            id: id,
            name: "get_content_chunk",
            arguments: new
            {
                ResourceKey = resourceKey,
                ChunkIndex = 0
            }
        );

        statusCode.Should().Be(HttpStatusCode.OK);
        response.Should().BeValidRpcJsonResponse(id);
    }
}