using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Channels;

namespace SearchMcp.Infrastructure;

public sealed class ChannelProvider
{
    [field: AllowNull, MaybeNull]
    private ConcurrentDictionary<ChannelKey, object> Channels => field ??= [];

    internal void AddUnboundedChannel<T>(ChannelKey key, UnboundedChannelOptions options)
    {
        if (Channels.ContainsKey(key))
        {
            throw new ArgumentException();
        }

        var channel = Channel.CreateUnbounded<T>(options);

        Channels.TryAdd(key, channel);
    }

    internal void AddBoundedChannel<T>(ChannelKey key, BoundedChannelOptions options)
    {
        if (Channels.ContainsKey(key))
        {
            throw new ArgumentException();
        }

        var channel = Channel.CreateBounded<T>(options);

        Channels.TryAdd(key, channel);
    }

    public bool TryGetChannelReader<T>(
        ChannelKey key,
        [MaybeNullWhen(returnValue: false)] out ChannelReader<T> channel
    )
    {
        channel = null;

        if (!Channels.TryGetValue(key, out var obj) || obj is not Channel<T> ch)
        {
            return false;
        }

        channel = ch.Reader;

        return true;
    }

    public ChannelReader<T> GetChannelReader<T>(ChannelKey key) =>
        TryGetChannelReader<T>(key, out var channel)
            ? channel
            : throw new ArgumentException();

    public bool TryGetChannelWriter<T>(
        ChannelKey key,
        [MaybeNullWhen(returnValue: false)] out ChannelWriter<T> channel
    )
    {
        channel = null;

        if (!Channels.TryGetValue(key, out var obj) || obj is not Channel<T> ch)
        {
            return false;
        }

        channel = ch.Writer;

        return true;
    }

    public ChannelWriter<T> GetChannelWriter<T>(ChannelKey key) =>
        TryGetChannelWriter<T>(key, out var channel)
            ? channel
            : throw new ArgumentException();

    private bool TryGetChannel<T>(
        ChannelKey key,
        [MaybeNullWhen(returnValue: false)] out Channel<T> channel
    )
    {
         channel = Channels.TryGetValue(key, out var obj) && obj is Channel<T> ch
                ? ch
                : null;

        return channel is not null;
    }

    public bool ContainsKey(ChannelKey key) => Channels.ContainsKey(key);
}