using System;
using System.Collections.Generic;
using SearchMcp.Infrastructure;
using Xunit;
using AwesomeAssertions;

namespace SearchMcp.Infrastructure.Tests;

public class ContentChunkerTests
{
    [Fact]
    public void ChunkContent_ShouldThrow_WhenChunkSizeLessThanOrEqualToOverlap()
    {
        var chunker = new ContentChunker();
        Action act1 = () => chunker.ChunkContent("test", 5, 5);
        Action act2 = () => chunker.ChunkContent("test", 4, 5);
        act1
            .Should()
            .Throw<ArgumentException>()
            .WithMessage("The chunk size must be larger than the overlap size");
        act2
            .Should()
            .Throw<ArgumentException>()
            .WithMessage("The chunk size must be larger than the overlap size");
    }

    [Fact]
    public void ChunkContent_ShouldReturnSingleChunk_WhenContentFitsInChunkSize()
    {
        var chunker = new ContentChunker();
        var content = "This is a short sentence.";
        var result = chunker.ChunkContent(content, 100, 0);
        result.Should().HaveCount(1);
        result[0].Should().Be(content);
    }

    [Fact]
    public void ChunkContent_ShouldReturnMultipleChunks_WithOverlap()
    {
        var chunker = new ContentChunker();
        var content = string.Join(" ", Enumerable.Range(1, 50));
        var result = chunker.ChunkContent(content, 10, 2);

        List<string> expected =
        [
            "1 2 3 4 5 ",
            "5 6 7 8 9 ",
            "9 10 11 12 13 ",
            "13 14 15 16 17 ",
            "17 18 19 20 21 ",
            "21 22 23 24 25 ",
            "25 26 27 28 29 ",
            "29 30 31 32 33 ",
            "33 34 35 36 37 ",
            "37 38 39 40 41 ",
            "41 42 43 44 45 ",
            "45 46 47 48 49 ",
            "49 50"
        ];

        result.Count.Should().BeGreaterThan(1);
        result.Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void ChunkContent_ShouldHandleEmptyInput()
    {
        var chunker = new ContentChunker();
        var result = chunker.ChunkContent(string.Empty, 10, 0);
        result.Should().BeEmpty();
    }
}