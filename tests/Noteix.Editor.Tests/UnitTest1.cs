using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Editor.Tests;

public class DocumentBufferTests
{
    [Fact]
    public void UndoReturnsToCleanState()
    {
        var buffer = new DocumentBuffer(new("C:/temp/test.txt", new("original", TextEncoding.Utf8, false, LineEnding.CrLf), "hash"));
        buffer.Document.Insert(0, "new "); Assert.True(buffer.IsModified);
        buffer.Document.UndoStack.Undo(); Assert.False(buffer.IsModified);
        buffer.Document.UndoStack.Redo(); Assert.True(buffer.IsModified);
    }
    [Fact] public void EncodingChangeIsDirty() { var buffer = new DocumentBuffer(); buffer.Encoding = TextEncoding.Utf8Bom; Assert.True(buffer.IsModified); buffer.Encoding = TextEncoding.Utf8; Assert.False(buffer.IsModified); }
    [Fact]
    public void SavingSnapshotDoesNotMarkLaterEditsAsSaved()
    {
        var buffer = new DocumentBuffer(); buffer.Document.Text = "snapshot";
        buffer.Document.Text = "later edit"; buffer.AcceptSave("test.txt", "hash", "snapshot", TextEncoding.Utf8);
        Assert.True(buffer.IsModified);
    }
    [Fact]
    public void OpeningSamePathReturnsSameBuffer()
    {
        var registry = new DocumentRegistry(); var loaded = new LoadedText(Path.GetFullPath("test.txt"), new("abc", TextEncoding.Utf8, false, LineEnding.CrLf), "hash");
        var first = registry.Open(loaded); first.Document.Insert(0, "changed");
        Assert.Same(first, registry.Open(loaded)); Assert.StartsWith("changed", registry.Open(loaded).Document.Text);
    }
    [Fact]
    public void SaveAsRekeysRegistry()
    {
        var registry = new DocumentRegistry(); var loaded = new LoadedText(Path.GetFullPath("before.txt"), new("abc", TextEncoding.Utf8, false, LineEnding.CrLf), "hash");
        var buffer = registry.Open(loaded); registry.RegisterSave(buffer, "after.txt");
        Assert.Null(registry.Find("before.txt")); Assert.Same(buffer, registry.Find("after.txt"));
    }
    [Fact]
    public void ConversionCanBeUndone()
    {
        var buffer = new DocumentBuffer(new("test.txt", new("a\r\nb\r\n", TextEncoding.Utf8, false, LineEnding.CrLf), "hash"));
        buffer.ConvertLines(LineEnding.Lf); Assert.Equal("a\nb\n", buffer.Document.Text);
        buffer.Document.UndoStack.Undo(); Assert.False(buffer.IsModified);
    }
    [Theory]
    [InlineData("txt")]
    [InlineData("log")]
    [InlineData("dat")]
    public void PlainTextHasNoHighlighting(string extension) { Assert.Null(SyntaxCatalog.Get("file." + extension, false)); }
    [Theory]
    [InlineData("html")]
    [InlineData("css")]
    [InlineData("js")]
    [InlineData("json")]
    [InlineData("cs")]
    [InlineData("xml")]
    [InlineData("yaml")]
    [InlineData("md")]
    [InlineData("ini")]
    [InlineData("sql")]
    public void LanguagesLoadInBothThemes(string extension)
    {
        foreach (var dark in new[] { false, true })
        {
            var definition = SyntaxCatalog.Get("file." + extension, dark); Assert.NotNull(definition);
            var document = new AvaloniaEdit.Document.TextDocument("# heading\n[section]\na: \"value\" // note\nSELECT 42 FROM table;\n<h1 class=\"title\">Text</h1>\n");
            using var highlighter = new AvaloniaEdit.Highlighting.DocumentHighlighter(document, definition);
            var sections = Enumerable.Range(1, document.LineCount).Sum(line => highlighter.HighlightLine(line).Sections.Count);
            Assert.True(sections > 0);
        }
    }
}
