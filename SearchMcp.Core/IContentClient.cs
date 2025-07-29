namespace SearchMcp.Core;

public interface IContentClient
{
    ValueTask<string> GetContentAsync(Uri uri, CancellationToken cancellationToken);
}