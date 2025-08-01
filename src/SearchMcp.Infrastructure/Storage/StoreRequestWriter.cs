using System.Text.Json;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;

namespace SearchMcp.Infrastructure.Storage;

public interface IStoreRequestWriter
{
    Task<string> WriteAsync(string key, object value, CancellationToken ct = default);
}

internal sealed class StoreRequestWriter(
    [FromKeyedServices(ChannelKey.Storage)] ChannelWriter<StoreRequest> writer
) : IStoreRequestWriter
{
    public async Task<string> WriteAsync(string key, object value, CancellationToken ct)
    {
        try
        {
            var json = JsonSerializer.Serialize(value);
            await writer.WriteAsync(new StoreRequest(key, json), ct);

            return key;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}