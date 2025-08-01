using System.ComponentModel;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using SearchMcp.Core;

namespace SearchMcp.Endpoints;

[McpServerToolType]
public sealed class SearchTools(ISearchServer searchServer, ILogger<SearchTools> logger)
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
        logger.LogInformation(
            "Search called with query: {Query}, pageCount: {PageCount}",
            query,
            pageCount
        );
        try
        {
            if (query is not { Length: > 0 } || pageCount < 0)
            {
                logger.LogWarning(
                    "Invalid search parameters. Query: {Query}, PageCount: {PageCount}",
                    query,
                    pageCount
                );
                throw new InvalidOperationException();
            }

            var response =
                await searchServer.SearchAsync(new SearchQuery(query, pageCount));

            logger.LogInformation("Search completed for query: {Query}", query);
            return JsonSerializer.Serialize(
                response,
                SearchMcpJsonSerializerContext.Default.SearchResponse
            );
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Search failed for query: {Query}", query);
            throw;
        }
    }
}