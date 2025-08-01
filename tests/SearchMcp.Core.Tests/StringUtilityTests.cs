using SearchMcp.Core.Utils;
using Xunit;
using AwesomeAssertions;

namespace SearchMcp.Core.Tests;

public class StringUtilityTests
{
    [Theory]
    [InlineData("---abc---", '-', "abc")]
    [InlineData("---abc-----", '-', "abc")]
    [InlineData("------abc---", '-', "abc")]
    [InlineData("---a---", '-', "a")]
    [InlineData("---a------", '-', "a")]
    [InlineData("-------a---", '-', "a")]
    [InlineData("abc", '-', "abc")]
    [InlineData("---", '-', "")]
    [InlineData("------", '-', "")]
    [InlineData("-a-b-c-", '-', "a-b-c")]
    [InlineData("", '-', "")]
    [InlineData("   hello   ", ' ', "hello")]
    [InlineData("xyxhelloxyx", 'x', "yxhelloxy")]
    public void Trim_RemovesSpecifiedCharFromBothEnds(
        string input,
        char trimChar,
        string expected
    )
    {
        // Act
        var result = StringUtils.Trim(input.AsSpan(), trimChar);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void Trim_WithNoTrimCharPresent_ReturnsOriginalString()
    {
        var input = "hello";
        var result = StringUtils.Trim(input.AsSpan(), '-');
        result.Should().Be("hello");
    }

    [Fact]
    public void Trim_EmptyString_ReturnsEmptyString()
    {
        var result = StringUtils.Trim(string.Empty.AsSpan(), '-');
        result.Should().Be("");
    }
}