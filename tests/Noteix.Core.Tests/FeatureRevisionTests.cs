using Noteix.Core;

namespace Noteix.Core.Tests;

public sealed class ProjectSearchTests
{
    private static string Root()
    {
        var root = Path.Combine(Path.GetTempPath(), "noteix-search-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        return root;
    }

    private static ProjectSearchResult Search(string root, string query, string? include = null, string? exclude = null, SearchOptions? options = null, IReadOnlyDictionary<string, string>? overrides = null)
        => ProjectSearch.Search(new(root, query, options ?? new SearchOptions(), include, exclude), default, overrides);

    [Fact]
    public void FindsMatchesWithLineAndColumnAndSkipsExcludedDirectories()
    {
        var root = Root();
        try
        {
            Directory.CreateDirectory(Path.Combine(root, "sub"));
            Directory.CreateDirectory(Path.Combine(root, "bin"));
            File.WriteAllText(Path.Combine(root, "a.cs"), "first Hello\nsecond hello\n");
            File.WriteAllText(Path.Combine(root, "sub", "b.txt"), "Hello world\n");
            File.WriteAllText(Path.Combine(root, "bin", "hidden.cs"), "Hello\n");
            var result = Search(root, "hello");
            Assert.Equal(3, result.TotalMatches);
            Assert.Equal(2, result.Files.Count);
            Assert.Equal("a.cs", Path.GetFileName(result.Files[0].Path));
            Assert.Equal((1, 7, 5), (result.Files[0].Matches[0].Line, result.Files[0].Matches[0].Column, result.Files[0].Matches[0].Length));
            Assert.Equal(2, result.Files[0].Matches.Count);
            Assert.Equal("sub", Path.GetFileName(Path.GetDirectoryName(result.Files[1].Path)!));
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void RespectsCaseWholeWordRegexMasksAndBinaryFiles()
    {
        var root = Root();
        try
        {
            File.WriteAllText(Path.Combine(root, "a.cs"), "cat scatter CAT\n");
            File.WriteAllText(Path.Combine(root, "b.md"), "cat and cat\n");
            File.WriteAllBytes(Path.Combine(root, "binary.bin"), [0, 1, 2, 3]);
            Assert.Equal(3, Search(root, "cat", options: new(MatchCase: true, WholeWord: true)).TotalMatches);
            Assert.Equal(4, Search(root, "cat", options: new(MatchCase: false, WholeWord: true)).TotalMatches);
            Assert.Equal(2, Search(root, "cat", include: "*.md", options: new(WholeWord: true)).TotalMatches);
            Assert.Equal(2, Search(root, "cat", exclude: "*.md", options: new(WholeWord: true)).TotalMatches);
            Assert.Equal(4, Search(root, @"\bcat\b", options: new(Regex: true, MatchCase: false)).TotalMatches);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void UsesOpenBufferTextAndTruncatesAtLimit()
    {
        var root = Root();
        try
        {
            var path = Path.Combine(root, "a.txt");
            File.WriteAllText(path, "alpha\n");
            var overrides = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) { [path] = "beta beta\n" };
            var result = ProjectSearch.Search(new(root, "beta", new SearchOptions()), default, overrides);
            Assert.Equal(2, result.TotalMatches);
            var limited = ProjectSearch.Search(new(root, "beta", new SearchOptions(MatchCase: true), MaxResults: 1), default, overrides);
            Assert.Equal(1, limited.TotalMatches);
            Assert.True(limited.Truncated);
        }
        finally { Directory.Delete(root, true); }
    }

    [Fact]
    public void RejectsEmptyQuery()
    {
        var root = Root();
        try { Assert.Throws<ArgumentException>(() => Search(root, "  ")); }
        finally { Directory.Delete(root, true); }
    }
}
