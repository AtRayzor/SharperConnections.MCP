using Microsoft.ML.Tokenizers;
using SearchMcp.Core;

namespace SearchMcp.Infrastructure;

internal class ContentChunker : IContentChunker
{
    public IReadOnlyList<string> ChunkContent(
        string input,
        int chunkSize,
        int overlap
    )
    {
        if (input is [])
        {
            return [];
        }
        
        if (chunkSize <= overlap)
        {
            throw new ArgumentException(
                "The chunk size must be larger than the overlap size"
            );
        }

        var tokenizer = TiktokenTokenizer.CreateForEncoding("cl100k_base");
        var tokens = tokenizer.EncodeToTokens(input, out _);

        return CreateChunks(tokens, tokenizer, chunkSize, overlap);
    }

    private static List<string> CreateChunks(
        IReadOnlyList<EncodedToken> tokens,
        TiktokenTokenizer tokenizer,
        int chunkSize,
        int overlap
    )
    {
        List<string>? chunkList = null;
        ReadOnlySpan<int> tokenSpan = [..tokens.Select(t => t.Id)];

        if (tokenSpan.Length <= chunkSize)
        {
            return [tokenizer.Decode(tokenSpan.ToArray())];
        }

        var tokenIndex = 0;

        while (tokenIndex < tokenSpan.Length)
        {
            var chunkEnd = CalculateChunkEndIndex(
                tokenIndex,
                chunkSize,
                tokenSpan.Length
            );

            chunkList ??= [];
            var chunk = tokenSpan[tokenIndex .. chunkEnd];
            var decodedChunk = tokenizer.Decode(chunk.ToArray());
            chunkList.Add(decodedChunk);

            tokenIndex += chunkSize - overlap;
        }

        return chunkList ?? [];

        static int CalculateChunkEndIndex(int index, int chunkSize, int tokenCount)
        {
            var sum = index + chunkSize;

            return sum <= tokenCount ? sum : tokenCount;
        }
    }
}