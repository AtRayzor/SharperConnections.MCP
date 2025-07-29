using SearchMcp.Core;

namespace SearchMcp.Infrastructure;

internal sealed class SearXngSearchServer(HttpClient httpClient) : ISearchServer
{
    private const string BaseUrl = "http://localhost:5005";

    public async ValueTask<SearchResponse> SearchAsync(
        SearchQuery query,
        CancellationToken cancellationToken
    )
    {
        var serverQuery = new SearXngSearchServerQuery(
            Q: query.Query,
            PageNo: 1 // SearXNG uses PageNo, not PageCount; adjust as needed
        );
        return await QueryServerAsync(serverQuery);
    }

    private async Task<SearchResponse> QueryServerAsync(
        SearXngSearchServerQuery serverQuery
    )
    {
        var url =
            $"{BaseUrl}/search?q={Uri.EscapeDataString(serverQuery.Q)}"
            + $"&format=json&page={serverQuery.PageNo}";
        using var response = await httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync();
        // For now, just return the raw JSON as Content and Template
        return new SearchResponse(url, content, "json");
    }
}