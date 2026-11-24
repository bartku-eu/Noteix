using Noteix.Core;
namespace Noteix.Core.Tests;

public sealed class FolderFilesTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "Noteix-folder-tests-" + Guid.NewGuid());
    public FolderFilesTests() => Directory.CreateDirectory(root);
    [Fact]
    public void ListingOrdersDirectoriesBeforeFiles()
    {
        FolderFiles.Create(root, root, "z", true); FolderFiles.Create(root, root, "a.txt", false);
        var listing = FolderFiles.List(root, root); Assert.True(listing.Entries[0].IsDirectory); Assert.Equal("a.txt", listing.Entries[1].Name);
    }
    [Theory]
    [InlineData("..")]
    [InlineData("../escape")]
    [InlineData("a/b.txt")]
    [InlineData("a\\b.txt")]
    [InlineData(" ")]
    [InlineData("name.")]
    public void RejectsInvalidNames(string name) => Assert.Throws<ArgumentException>(() => FolderFiles.Create(root, root, name, false));
    [Fact] public void RejectsOutsidePath() => Assert.Throws<IOException>(() => FolderFiles.ValidatePath(root, Path.Combine(root, "..", "outside.txt")));
    [Fact]
    public void CreateDoesNotOverwrite()
    {
        var path = FolderFiles.Create(root, root, "keep.txt", false); File.WriteAllText(path, "keep");
        Assert.Throws<IOException>(() => FolderFiles.Create(root, root, "keep.txt", false)); Assert.Equal("keep", File.ReadAllText(path));
    }
    [Fact]
    public void RenamePreservesUnicodeAndBytes()
    {
        var path = FolderFiles.Create(root, root, "start.txt", false); File.WriteAllText(path, "Zażółć");
        var renamed = FolderFiles.RenameFile(root, path, "żółte notatki.txt"); Assert.False(File.Exists(path)); Assert.Equal("Zażółć", File.ReadAllText(renamed));
    }
    [Fact]
    public void RenameCannotReplaceAnotherFile()
    {
        var path = FolderFiles.Create(root, root, "a.txt", false); var other = FolderFiles.Create(root, root, "b.txt", false); File.WriteAllText(other, "keep");
        Assert.Throws<IOException>(() => FolderFiles.RenameFile(root, path, "b.txt")); Assert.True(File.Exists(path)); Assert.Equal("keep", File.ReadAllText(other));
    }
    [Fact]
    public void FilterSearchesSubfolders()
    {
        var sub = FolderFiles.Create(root, root, "nested", true); FolderFiles.Create(root, sub, "Żółć.txt", false);
        var matches = FolderFiles.Search(root, "żół"); Assert.Single(matches.Entries); Assert.Contains("nested", matches.Entries[0].Name);
    }
    [Fact]
    public void FilterReportsLimits()
    {
        FolderFiles.Create(root, root, "a.txt", false); FolderFiles.Create(root, root, "b.txt", false);
        var matches = FolderFiles.Search(root, ".txt", resultLimit: 1); Assert.Single(matches.Entries); Assert.True(matches.Truncated);
    }
    [Fact]
    public void CancelledSearchStops()
    {
        using var cancel = new CancellationTokenSource(); cancel.Cancel();
        Assert.Throws<OperationCanceledException>(() => FolderFiles.Search(root, "a", cancel.Token));
    }
    [Fact]
    public void HistoryTruncatesForwardBranch()
    {
        var history = new NavigationHistory<object>(); var a = new object(); var b = new object(); var c = new object();
        history.Visit(a); history.Visit(b); Assert.Same(a, history.Move(-1)); history.Visit(c); Assert.False(history.CanForward); Assert.Same(a, history.Move(-1)); Assert.Same(c, history.Move(1));
    }
    [Fact]
    public void RepeatedVisitDoesNotDuplicateHistory()
    {
        var history = new NavigationHistory<object>(); var a = new object(); history.Visit(a); history.Visit(a); Assert.False(history.CanBack);
    }
    [Fact]
    public void RemovingHistoryItemDoesNotLoseOtherEntries()
    {
        var history = new NavigationHistory<object>(); var a = new object(); var b = new object(); var c = new object(); history.Visit(a); history.Visit(b); history.Visit(c); history.Remove(b); Assert.Same(a, history.Move(-1)); Assert.Same(c, history.Move(1));
    }
    public void Dispose()
    {
        if (!Path.GetFullPath(root).StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
        Directory.Delete(root, true);
    }
}
