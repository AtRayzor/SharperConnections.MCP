namespace SearchMcp.Core;

public interface IContentService
{
    public ValueTask<string> GetContentAsync(
        string url,
        int chunkSize,
        int overlap,
        CancellationToken ct
    );
}