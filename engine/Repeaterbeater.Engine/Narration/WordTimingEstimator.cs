namespace Repeaterbeater.Engine.Narration;

public sealed record WordTiming(string Word, double Start, double End);

public static class WordTimingEstimator
{
    public static List<WordTiming> Estimate(string sentence, double sentenceStart, double sentenceDuration)
    {
        var words = sentence.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var weights = words.Select(Weight).ToArray();
        var total = weights.Sum();

        var result = new List<WordTiming>(words.Length);
        var t = sentenceStart;
        for (var i = 0; i < words.Length; i++)
        {
            var d = sentenceDuration * weights[i] / total;
            result.Add(new WordTiming(words[i], t, t + d));
            t += d;
        }
        return result;
    }

    private static double Weight(string word)
    {
        double letters = word.Count(char.IsLetterOrDigit);
        double pause = word[^1] switch
        {
            ',' or ';' or ':' => 2,
            '.' or '!' or '?' or '…' => 3,
            _ => 0
        };
        return Math.Max(letters, 1) + pause;
    }
}