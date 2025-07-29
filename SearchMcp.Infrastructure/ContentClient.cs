using SearchMcp.Core;

namespace SearchMcp.Infrastructure;

public class ContentClient(HttpClient client) : IContentClient
{
    public async ValueTask<string> GetContentAsync(
        Uri uri,
        CancellationToken cancellationToken
    )
    {
        return await client.GetStringAsync(uri, cancellationToken);
    }
}