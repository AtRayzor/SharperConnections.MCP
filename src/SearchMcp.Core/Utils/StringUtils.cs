namespace SearchMcp.Core.Utils;

public static class StringUtils
{
    public static string Trim(ReadOnlySpan<char> content, char trimChar)
    {
        if (content.Length is 0)
        {
            return string.Empty;
        }

        var headIndex = 0;
        var tailInex = content.Length;
        var headIsComplete = false;
        var tailIsComplete = false;

        for (var i = 0; i < content.Length; i++)
        {
            if (content[i] != trimChar)
            {
                headIsComplete = true;
            }

            var iTail = i + 1;

            if (content[^iTail] != trimChar)
            {
                tailIsComplete = true;
            }

            if (headIsComplete && tailIsComplete)
            {
                break;
            }

            if (!headIsComplete && content[i] == trimChar)
            {
                headIndex++;
            }

            if (!tailIsComplete && content[^iTail] == trimChar)
            {
                tailInex--;
            }

            if (headIndex == tailInex)
            {
                return content[headIndex] != trimChar
                    ? content[headIndex].ToString()
                    : string.Empty;
            }

            if (tailInex < headIndex)
            {
                return string.Empty;
            }
        }

        return new string(content[headIndex..tailInex]);
    }
}