using DiffPlex;
namespace Noteix.Core;

public enum DifferenceKind { Added, Removed, Modified }
public sealed record DifferenceHunk(int LeftStart, int LeftCount, int RightStart, int RightCount)
{
    public DifferenceKind Kind => LeftCount == 0 ? DifferenceKind.Added : RightCount == 0 ? DifferenceKind.Removed : DifferenceKind.Modified;
}
public sealed record LineDifference(int Line, DifferenceKind Kind, int Start, int Length);
public sealed record ComparisonResult(IReadOnlyList<DifferenceHunk> Hunks, IReadOnlyList<LineDifference> LeftLines, IReadOnlyList<LineDifference> RightLines, bool LineEndingsDiffer);

public static class TextComparison
{
    public const int MaximumCharacters = 1_000_000;
    public const int MaximumLines = 10_000;
    public static ComparisonResult Compare(string left, string right)
    {
        if (left.Length > MaximumCharacters || right.Length > MaximumCharacters) throw new ArgumentException("Porównywanie obsługuje do 1 miliona znaków i 10000 wierszy na dokument.");
        var a = Normalize(left); var b = Normalize(right);
        if (a.Count(c => c == '\n') >= MaximumLines || b.Count(c => c == '\n') >= MaximumLines) throw new ArgumentException("Porównywanie obsługuje do 1 miliona znaków i 10000 wierszy na dokument.");
        var diff = new Differ().CreateCustomDiffs(a, b, false, text => text.Split('\n'));
        var hunks = diff.DiffBlocks.Select(d => new DifferenceHunk(d.DeleteStartA, d.DeleteCountA, d.InsertStartB, d.InsertCountB)).ToArray();
        var oldLines = new List<LineDifference>(); var newLines = new List<LineDifference>();
        foreach (var hunk in hunks)
        {
            var paired = Math.Min(hunk.LeftCount, hunk.RightCount);
            for (var i = 0; i < hunk.LeftCount; i++)
            {
                var line = diff.PiecesOld[hunk.LeftStart + i]; var span = i < paired ? ChangedSpan(line, diff.PiecesNew[hunk.RightStart + i]) : (0, line.Length);
                oldLines.Add(new(hunk.LeftStart + i + 1, i < paired ? DifferenceKind.Modified : DifferenceKind.Removed, span.Item1, span.Item2));
            }
            for (var i = 0; i < hunk.RightCount; i++)
            {
                var line = diff.PiecesNew[hunk.RightStart + i]; var span = i < paired ? ChangedSpan(line, diff.PiecesOld[hunk.LeftStart + i]) : (0, line.Length);
                newLines.Add(new(hunk.RightStart + i + 1, i < paired ? DifferenceKind.Modified : DifferenceKind.Added, span.Item1, span.Item2));
            }
        }
        return new(hunks, oldLines, newLines, left != right && a == b);
    }
    private static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
    private static (int, int) ChangedSpan(string value, string other)
    {
        var prefix = 0; while (prefix < Math.Min(value.Length, other.Length) && value[prefix] == other[prefix]) prefix++;
        if (prefix > 0 && prefix < value.Length && char.IsLowSurrogate(value[prefix])) prefix--;
        var suffix = 0;
        while (suffix < Math.Min(value.Length - prefix, other.Length - prefix) && value[^(suffix + 1)] == other[^(suffix + 1)]) suffix++;
        if (suffix > 0 && suffix < value.Length && char.IsLowSurrogate(value[value.Length - suffix])) suffix--;
        return (prefix, value.Length - prefix - suffix);
    }
}
