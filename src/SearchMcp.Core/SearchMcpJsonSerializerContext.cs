using System.Text.Json.Serialization;
using SearchMcp.Core.Dtos;

namespace SearchMcp.Core;

[JsonSerializable(typeof(SearchResponse))]
[JsonSerializable(typeof(ChunksInfoDto))]
[JsonSerializable(typeof(ChunkDto))]
public partial class SearchMcpJsonSerializerContext : JsonSerializerContext;