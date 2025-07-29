using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using HtmlAgilityPack;
using SearchMcp.Core;

namespace SearchMcp.Infrastructure;

internal class ContentNormalizer : IContentNormalizer
{
    [field: AllowNull, MaybeNull]
    private static ImmutableHashSet<string> DefaultElementsToRemove =>
        field ??= ["script", "style", "link", "meta"];

    public string Normalize(string rawHtml)
    {
        var document = new HtmlDocument();
        document.LoadHtml(rawHtml);

        return RemoveElements(rawHtml);
    }

    private static string RemoveElements(
        string html,
        string[]? elementsToRemove = null
    )
    {
        var removeSet = elementsToRemove?.ToImmutableHashSet() ?? DefaultElementsToRemove;
        var document = new HtmlDocument();
        document.LoadHtml(html);
        var documentNode = document.DocumentNode;
        CleanNode(documentNode, removeSet);
        
        return documentNode.OuterHtml;
    }

    private static void CleanNode(
        HtmlNode node,
        ImmutableHashSet<string> removeNodesSet
    )
    {
        var nextSibling = node is { NextSibling: { } ns } ? ns : null;

        if (node is { NodeType: HtmlNodeType.Element, Name: { } name }
            && removeNodesSet.Contains(name))
        {
            node.Remove();

            if (nextSibling is null)
            {
                return;
            }

            CleanNode(nextSibling, removeNodesSet);

            return;
        }

        if (nextSibling is not null)
        {
            CleanNode(nextSibling, removeNodesSet);
        }

        if (node.FirstChild is { } firstChild)
        {
            CleanNode(firstChild, removeNodesSet);
        }

        if (node.Attributes is not [])
        {
            node.Attributes.RemoveAll();
        }

        if (GetNextNode(node, nextSibling) is not { } nextNode)
        {
            return;
        }

        static HtmlNode? GetNextNode(HtmlNode currentNode, HtmlNode? siblingNode)
        {
            if (siblingNode is not null)
            {
                return siblingNode;
            }

            return currentNode is { FirstChild: { } firstChild }
                ? firstChild
                : null;
        }
    }
}