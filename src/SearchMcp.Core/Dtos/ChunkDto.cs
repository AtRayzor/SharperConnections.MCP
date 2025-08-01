using System.Text.Json.Serialization;

namespace SearchMcp.Core.Dtos;

public sealed record ChunkDto(
    [property: JsonPropertyName("resourceKey")]
    string ResourceKey,
    [property: JsonPropertyName("chunkIndex")]
    int ChunkIndex,
    [property: JsonPropertyName("chunkContent")]
    string ChunkContent
);