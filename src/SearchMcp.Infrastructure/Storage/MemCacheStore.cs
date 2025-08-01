using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Microsoft.Extensions.Caching.Distributed;
using SearchMcp.Core.Utils;

namespace SearchMcp.Infrastructure.Storage;

internal class MemCacheStore(IDistributedCache cache) : IStore
{
    public async Task<string?> GetStringAsync(string key)
    {
        return await cache.GetStringAsync(key);
    }

    public async Task<T?> GetValueFromJsonAsync<T>(
        string key,
        JsonTypeInfo<T>? jsonTypeInfo
    )
    {
        if (await GetStringAsync(key) is not { } content)
        {
            return default;
        }
        
        try
        {
            return jsonTypeInfo is null
                ? JsonSerializer.DeserializerNormalized<T>(content)
                : JsonSerializer.DeserializerNormalized(content, jsonTypeInfo);
        }
        catch (JsonException e)
        {
            Console.WriteLine(e);
            throw;
        }
    }

    public async Task<bool> TrySetValueAsync(string key, object value)
    {
        try
        {
            var json = JsonSerializer.Serialize(value);
            await cache.SetStringAsync(key, json);

            return true;
        }
        catch (JsonException)
        {
            return false;
        }
    }
}