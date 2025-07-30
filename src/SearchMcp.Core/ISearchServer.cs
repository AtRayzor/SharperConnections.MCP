namespace SearchMcp.Core;

public interface ISearchServer
{
    ValueTask<SearchResponse> SearchAsync(
        SearchQuery query,
        CancellationToken cancellationToken = default
    );
}