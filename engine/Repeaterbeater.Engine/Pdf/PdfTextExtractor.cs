using System.Text;
using System.Text.RegularExpressions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Repeaterbeater.Engine.Pdf;

public sealed record PdfLine(double YRatio, string Text);

public sealed class PdfTextExtractor : IDisposable
{
    private const double TopZone = 0.90;    
    private const double BottomZone = 0.08; 
    private const int MinRepeatPages = 3;   

    private static readonly Regex Digits = new(@"\d+");
    private static readonly Regex PageNumber = new(@"^[-–\s]*\d{1,4}[-–\s]*$");

    private readonly PdfDocument _doc;
    private readonly HashSet<string> _repeatedMarginLines;

    public int PageCount => _doc.NumberOfPages;

    public PdfTextExtractor(string path)
    {
        _doc = PdfDocument.Open(path);
        _repeatedMarginLines = FindRepeatedMarginLines();
    }

    public string GetPageText(int pageNumber)
    {
        var sb = new StringBuilder();
        foreach (var line in GetLines(_doc.GetPage(pageNumber)))
        {
            if (IsBoilerplate(line)) continue;
            AppendLine(sb, line.Text);
        }
        return sb.ToString().Trim();
    }

    public IEnumerable<PdfLine> GetRemovedLines(int pageNumber) =>
        GetLines(_doc.GetPage(pageNumber)).Where(IsBoilerplate);

    private static List<PdfLine> GetLines(Page page) =>
        page.GetWords()
            .GroupBy(w => Math.Round(w.BoundingBox.Bottom))
            .OrderByDescending(g => g.Key)
            .Select(g => new PdfLine(
                g.Key / page.Height,
                string.Join(' ', g.OrderBy(w => w.BoundingBox.Left).Select(w => w.Text))))
            .ToList();

    private bool IsBoilerplate(PdfLine line)
    {
        var inMargin = line.YRatio >= TopZone || line.YRatio <= BottomZone;
        if (!inMargin) return false;
        return PageNumber.IsMatch(line.Text) || _repeatedMarginLines.Contains(Signature(line.Text));
    }


    private HashSet<string> FindRepeatedMarginLines()
    {
        var pagesPerLine = new Dictionary<string, int>();
        foreach (var page in _doc.GetPages())
        {
            var signatures = GetLines(page)
                .Where(l => l.YRatio >= TopZone || l.YRatio <= BottomZone)
                .Select(l => Signature(l.Text))
                .Where(s => s.Length > 0)
                .Distinct();

            foreach (var s in signatures)
                pagesPerLine[s] = pagesPerLine.GetValueOrDefault(s) + 1;
        }
        return pagesPerLine
            .Where(kv => kv.Value >= MinRepeatPages)
            .Select(kv => kv.Key)
            .ToHashSet();
    }

    private static string Signature(string text) =>
        Digits.Replace(text, "").Trim().ToLowerInvariant();

    private static void AppendLine(StringBuilder sb, string line)
    {
        if (sb.Length >= 2 && sb[^1] == '-' && char.IsLetter(sb[^2]))
        {
            sb.Length--;
            sb.Append(line);
            return;
        }
        if (sb.Length > 0) sb.Append(' ');
        sb.Append(line);
    }

    public void Dispose() => _doc.Dispose();
}