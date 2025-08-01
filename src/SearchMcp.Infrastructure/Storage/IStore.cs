using System.Text.Json.Serialization.Metadata;

namespace SearchMcp.Infrastructure.Storage;

public interface IStore
{
    Task<string?> GetStringAsync(string key);
    Task<T?> GetValueFromJsonAsync<T>(string key, JsonTypeInfo<T>? jsonTypeInfo = null);
    Task<bool> TrySetValueAsync(string key, object value);
}