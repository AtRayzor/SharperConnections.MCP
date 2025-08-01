namespace SearchMcp.Infrastructure.Storage;

public interface IStoreRequestReceiver
{
    ValueTask StartAsync();
    internal Task StoreAsync();
}