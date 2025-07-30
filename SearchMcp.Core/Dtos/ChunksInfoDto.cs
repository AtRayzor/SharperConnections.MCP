using System.Text.Json.Serialization;

namespace SearchMcp.Core.Dtos;


public sealed record ChunksInfoDto(
    [property: JsonPropertyName("sessionId")]
    string SessionId,
    [property: JsonPropertyName("resourceKey")]
    string ResourceKey,
    [property: JsonPropertyName("chunkCount")]
    int ChunkCount,
    [property: JsonPropertyName("instructions")]
    string Instructions
);