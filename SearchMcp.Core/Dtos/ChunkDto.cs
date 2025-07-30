namespace SearchMcp.Core.Dtos;

public sealed record ChunkDto(
    string SessionId,
    string ResourceKey,
    int ChunkIndex,
    string ChunkContent
);