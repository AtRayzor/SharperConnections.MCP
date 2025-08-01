using System.Runtime.InteropServices;
using System.Threading.Channels;
using Microsoft.Extensions.DependencyInjection;
using SearchMcp.Infrastructure.Storage;

namespace SearchMcp.Infrastructure;

internal static class ChannelProviderFactory
{
    public static ChannelProvider Create(IServiceProvider serviceProvider)
    {
        var channelProvider = new ChannelProvider();

        channelProvider.AddUnboundedChannel<StoreRequest>(
            ChannelKey.Storage,
            new UnboundedChannelOptions
            {
                AllowSynchronousContinuations = true,
            }
        );

        return channelProvider;
    }

    public static ChannelReader<T> GetReader<T>(
        IServiceProvider serviceProvider,
        object? key
    )
    {
        return GetChannelIo(serviceProvider, key, GetReaderFromProvider);

        static ChannelReader<T> GetReaderFromProvider(
            ChannelKey key,
            ChannelProvider provider
        ) => provider.GetChannelReader<T>(key);
    }

    public static ChannelWriter<T> GetWriter<T>(
        IServiceProvider serviceProvider,
        object? key
    )
    {
        return GetChannelIo(serviceProvider, key, GetWriterFromProvider);

        static ChannelWriter<T> GetWriterFromProvider(
            ChannelKey key,
            ChannelProvider provider
        ) => provider.GetChannelWriter<T>(key);
    }

    private static TChannelIo GetChannelIo<TChannelIo>(
        IServiceProvider serviceProvider,
        object? key,
        Func<ChannelKey, ChannelProvider, TChannelIo> getIo
    )
    {
        if (key is not ChannelKey channelKey)
        {
            throw new ArgumentException();
        }

        var channelProvider =
            serviceProvider.GetRequiredService<ChannelProvider>();

        return getIo.Invoke(channelKey, channelProvider);
    }
}