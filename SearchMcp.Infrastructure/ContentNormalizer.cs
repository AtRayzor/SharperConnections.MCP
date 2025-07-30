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
        string[]? elementsToRemove = null,
        string[]? attributeWhitelist = null
    )
    {
        var removeElementsSet =
            elementsToRemove?.ToImmutableHashSet() ?? DefaultElementsToRemove;
        var attributeWhitelistSet =
            attributeWhitelist?.ToImmutableHashSet() 
            ?? ["href", "src", "alt"];
        var document = new HtmlDocument();
        document.LoadHtml(html);
        var documentNode = document.DocumentNode;
        CleanNode(documentNode, removeElementsSet, attributeWhitelistSet);

        return documentNode.OuterHtml;
    }

    private static void CleanNode(
        HtmlNode node,
        ImmutableHashSet<string> removeNodesSet,
        ImmutableHashSet<string> attributeWhitelistSet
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

            CleanNode(nextSibling, removeNodesSet, attributeWhitelistSet);

            return;
        }

        if (nextSibling is not null)
        {
            CleanNode(nextSibling, removeNodesSet, attributeWhitelistSet);
        }

        if (node.FirstChild is { } firstChild)
        {
            CleanNode(firstChild, removeNodesSet, attributeWhitelistSet);
        }

        var attributesArray = new HtmlAttribute[node.Attributes.Count];
        node.Attributes.CopyTo(attributesArray, 0);

        foreach (var attribute in attributesArray)
        {
            if (attributeWhitelistSet.Contains(attribute.Name))
            {
                continue;
            }
            
            attribute.Remove();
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