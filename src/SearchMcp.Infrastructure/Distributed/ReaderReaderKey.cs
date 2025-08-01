namespace SearchMcp.Infrastructure;

public readonly record struct ChannelReaderKey(ChannelKey Key)
{
    public static implicit operator ChannelKey(ChannelReaderKey readerKey) =>
        readerKey.Key;

    public static implicit operator ChannelReaderKey(ChannelKey key) => new(key);
}

public readonly record struct ChannelWriterKey(ChannelKey Key)
{
    public static implicit operator ChannelKey(ChannelWriterKey readerKey) =>
        readerKey.Key;

    public static implicit operator ChannelWriterKey(ChannelKey key) => new(key);
}
