using System.Text.Json.Serialization;

namespace SearchMcp.Core;


[JsonSerializable(typeof(SearchResponse))]
public partial class SearchMcpJsonSerializerContext : JsonSerializerContext;