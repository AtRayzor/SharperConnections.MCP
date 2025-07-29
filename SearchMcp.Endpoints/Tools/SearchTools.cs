using System.ComponentModel;
using System.Text.Json;
using ModelContextProtocol.Server;
using SearchMcp.Core;

namespace SearchMcp.Endpoints;

[McpServerToolType]
public sealed class SearchTools(ISearchServer searchServer)
{
    private const string SearchToolDescription =
        "Returns a collection of search resluts based on the provided query.";

    private const string QueryDescription =
        "The query to be passed to the search engine.";

    private const string PageCountDescription = "The number of result pages to return.";

    [McpServerTool]
    [Description(SearchToolDescription)]
    public async ValueTask<string> Search(
        [Description(QueryDescription)] string query,
        [Description(PageCountDescription)] int pageCount
    )
    {
        if (query is not { Length: > 0 } || pageCount < 0)
        {
            throw new InvalidOperationException();
        }

        var response = await searchServer.SearchAsync(new SearchQuery(query, pageCount));

        return JsonSerializer.Serialize(
            response,
            SearchMcpJsonSerializerContext.Default.SearchResponse
        );
    }
}