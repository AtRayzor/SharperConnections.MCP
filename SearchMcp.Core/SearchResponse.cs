namespace SearchMcp.Core;

public sealed record SearchResponse(
    string Url,
    string Content,
    string Template
);