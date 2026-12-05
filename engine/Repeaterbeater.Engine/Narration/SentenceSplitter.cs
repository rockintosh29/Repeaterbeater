using System.Text;
using System.Text.RegularExpressions;

namespace Repeaterbeater.Engine.Narration;

public static class SentenceSplitter
{
    private const int MaxChars = 160;

    private static readonly Regex Boundary =
        new(@"(?<=[.!?…][""»”')\]]*)\s+", RegexOptions.Compiled);

    private static readonly Regex SoftBoundary =
        new(@"(?<=[,;:—])\s+", RegexOptions.Compiled);

    public static IReadOnlyList<string> Split(string text) =>
        Boundary.Split(text)
            .Select(s => s.Trim())
            .Where(s => s.Length > 0)
            .SelectMany(SplitLong)
            .ToList();

    private static IEnumerable<string> SplitLong(string sentence)
    {
        if (sentence.Length <= MaxChars)
        {
            yield return sentence;
            yield break;
        }

        var current = new StringBuilder();
        foreach (var part in SoftBoundary.Split(sentence))
        {
            if (current.Length > 0 && current.Length + part.Length + 1 > MaxChars)
            {
                yield return current.ToString();
                current.Clear();
            }
            if (current.Length > 0) current.Append(' ');
            current.Append(part);
        }
        if (current.Length > 0) yield return current.ToString();
    }
}