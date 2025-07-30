namespace SearchMcp.Core;

public interface IContentChunker
{
    IReadOnlyList<string> ChunkContent(string content, int chunkSize, int overlap);
}