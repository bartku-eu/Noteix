using Noteix.Core;
namespace Noteix.Core.Tests;

public sealed class TextComparisonTests
{
    [Theory][InlineData("")][InlineData("Zażółć 🐈\nsecond\n")][InlineData("same\rline")]
    public void IdenticalTextsHaveNoDifferences(string text) { var result = TextComparison.Compare(text, text); Assert.Empty(result.Hunks); Assert.False(result.LineEndingsDiffer); }
    [Fact] public void AddedAndRemovedLinesHaveCorrectAnchors()
    {
        var added = TextComparison.Compare("a\nc", "a\nb\nc"); var h = Assert.Single(added.Hunks);
        Assert.Equal(new DifferenceHunk(1, 0, 1, 1), h); Assert.Equal(DifferenceKind.Added, Assert.Single(added.RightLines).Kind); Assert.Empty(added.LeftLines);
        var removed = TextComparison.Compare("a\nb\nc", "a\nc"); Assert.Equal(new DifferenceHunk(1, 1, 1, 0), Assert.Single(removed.Hunks)); Assert.Equal(DifferenceKind.Removed, Assert.Single(removed.LeftLines).Kind);
    }
    [Fact] public void ReplacedLinesHighlightOnlyChangedMiddle()
    {
        var result = TextComparison.Compare("var count = 1;", "var count = 25;");
        Assert.Equal(new LineDifference(1, DifferenceKind.Modified, 12, 1), Assert.Single(result.LeftLines));
        Assert.Equal(new LineDifference(1, DifferenceKind.Modified, 12, 2), Assert.Single(result.RightLines));
    }
    [Fact] public void UnicodeSpansDoNotSplitSurrogatePairs()
    {
        var result = TextComparison.Compare("a😀b", "a😃b");
        Assert.Equal(1, Assert.Single(result.LeftLines).Start); Assert.Equal(2, Assert.Single(result.LeftLines).Length);
    }
    [Theory][InlineData("a\r\nb\r\n", "a\nb\n")][InlineData("a\rb", "a\nb")]
    public void LineEndingOnlyChangesAreReportedWithoutFalseLineChanges(string a, string b)
    { var result = TextComparison.Compare(a, b); Assert.Empty(result.Hunks); Assert.True(result.LineEndingsDiffer); }
    [Fact] public void WhitespaceCaseAndFinalNewlineRemainSignificant()
    {
        Assert.NotEmpty(TextComparison.Compare("a", "A").Hunks); Assert.NotEmpty(TextComparison.Compare("a", "a ").Hunks);
        Assert.NotEmpty(TextComparison.Compare("a", "a\n").Hunks);
    }
    [Fact] public void SeparateChangesRemainSeparate()
    {
        var result = TextComparison.Compare("before\none\nanchor\ntwo\nafter", "before\nONE\nanchor\nTWO\nafter");
        Assert.Equal(2, result.Hunks.Count); Assert.Equal(new[] { 2, 4 }, result.LeftLines.Select(l => l.Line));
    }
    [Fact] public void HunkRangesReconstructRandomChangedDocuments()
    {
        var random = new Random(42);
        for (var test = 0; test < 100; test++)
        {
            var a = Enumerable.Range(0, random.Next(1, 30)).Select(_ => random.Next(0, 8).ToString()).ToArray();
            var b = Enumerable.Range(0, random.Next(1, 30)).Select(_ => random.Next(0, 8).ToString()).ToArray();
            var result = TextComparison.Compare(string.Join("\n", a), string.Join("\n", b));
            var reconstructed = new List<string>(); var offset = 0;
            foreach (var h in result.Hunks) { reconstructed.AddRange(a.Skip(offset).Take(h.LeftStart - offset)); reconstructed.AddRange(b.Skip(h.RightStart).Take(h.RightCount)); offset = h.LeftStart + h.LeftCount; }
            reconstructed.AddRange(a.Skip(offset)); Assert.Equal(b, reconstructed);
        }
    }
    [Fact] public void LimitsRejectOversizedInputBeforeDiffing()
    {
        Assert.Throws<ArgumentException>(() => TextComparison.Compare(new string('a', TextComparison.MaximumCharacters + 1), ""));
        Assert.Throws<ArgumentException>(() => TextComparison.Compare(new string('\n', TextComparison.MaximumLines), ""));
    }
}
