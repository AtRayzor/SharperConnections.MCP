using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;

namespace SearchMcp.Infrastructure.Storage;

internal sealed class StoreRequestReceiver(
    [FromKeyedServices(ChannelKey.Storage)] ChannelReader<StoreRequest> reader,
    IStore store
) : IMessageReceiver, IAsyncDisposable
{
    private Task? _listenTask;

    public void Start(CancellationToken stoppingToken)
    {
        _listenTask = Task.Run(() => Listen(stoppingToken), stoppingToken);
    }

    private async Task Listen(CancellationToken ct)
    {
        await foreach (var message in reader.ReadAllAsync(ct))
        {
            await store.TrySetValueAsync(message.Key, message.Value);
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_listenTask is null)
        {
            return;
        }
        
        await _listenTask;
        _listenTask.Dispose();
    }
}