using System;
using SearchMcp.Infrastructure;
using Xunit;
using AwesomeAssertions;

namespace SearchMcp.Infrastructure.Tests;

public class ContentNormalizerTests
{
    private readonly ContentNormalizer _normalizer = new();

    [Fact]
    public void Normalize_ShouldRemoveScriptAndStyleElements()
    {
        var html =
            //lang=html
            "<html><head><style>body{}</style></head><body><script>alert('x');</script><div>Content</div></body></html>";
        var expected =
            //lang=html
            "<html><head></head><body><div>Content</div></body></html>";
        var result = _normalizer.Normalize(html);

        result.Should().Be(expected);
    }

    [Fact]
    public void Normalize_ShouldRemoveMetaAndLinkElements()
    {
        var html =
            //lang=html
            "<html><head><meta charset='utf-8'><link rel='stylesheet' href='style.css'></head><body>Text</body></html>";

        var expected =
            //lang=html
            "<html><head></head><body>Text</body></html>";
        
        var result = _normalizer.Normalize(html);
        
        result.Should().Be(expected);
    }
    
    [Fact]
    public void Normalize_ShouldPreserveOtherElements()
    {
        var html =
            //lang=html
            "<html><head><title>Fun Website</title></head><body><h1>Header</h1><p>Paragraph</p></body></html>";
        var result = _normalizer.Normalize(html);

        result.Should().Be(html);
    }

    [Fact]
    public void Normalize_StripsOffAttributes()
    {
        var html =
            //lang=html
            "<html><head><title>Fun Website</title></head><body class=\"body-class\"><div id=\"div1\" data-somedata=\"1\">Div 1</div><div class=\"div2-class\">Div 2</div></body></html>";
        var expected =
            //lang=html
            "<html><head><title>Fun Website</title></head><body><div>Div 1</div><div>Div 2</div></body></html>";
        
        var result = _normalizer.Normalize(html);

        result.Should().Be(expected);
    }
    
    
    [Fact]
    public void Normalize_RetainsHrefAndSrcAndAltAttributes()
    {
        var html =
            //lang=html
            "<html><head><title>Fun Website</title></head><body class=\"body-class\"><div id=\"div1\" data-somedata=\"1\">Some fun text<a href=\"/fun-link/\">Fun</a></div><div class=\"div2-class\"><img src=\"fun-photo.jpg\" alt=\"a really fun photo\"></div></body></html>";
        var expected =
            //lang=html
            "<html><head><title>Fun Website</title></head><body><div>Some fun text<a href=\"/fun-link/\">Fun</a></div><div><img src=\"fun-photo.jpg\" alt=\"a really fun photo\"></div></body></html>";
        
        var result = _normalizer.Normalize(html);

        result.Should().Be(expected);
    }
    

    [Fact]
    public void Normalize_ShouldHandleEmptyString()
    {
        var result = _normalizer.Normalize("");
        result.Should().BeEmpty();
    }

    [Fact]
    public void Normalize_ShouldHandleNullInput()
    {
        Action act = () => _normalizer.Normalize(null!);
        act.Should().Throw<ArgumentNullException>();
    }
}