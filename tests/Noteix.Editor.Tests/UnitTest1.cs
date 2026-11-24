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
    [InlineData("txt")][InlineData("log")][InlineData("dat")]
    public void PlainTextHasNoHighlighting(string extension) => Assert.Null(SyntaxCatalog.Scope("file." + extension));
    [Theory]
    [InlineData("cs", "source.cs")][InlineData("csx", "source.cs")]
    [InlineData("xaml", "text.xml")][InlineData("axaml", "text.xml")][InlineData("csproj", "text.xml")]
    [InlineData("slnx", "text.xml")][InlineData("props", "text.xml")][InlineData("targets", "text.xml")][InlineData("config", "text.xml")][InlineData("resx", "text.xml")]
    [InlineData("razor", "text.html.cshtml")][InlineData("cshtml", "text.html.cshtml")]
    [InlineData("tsx", "source.tsx")][InlineData("jsx", "source.js.jsx")][InlineData("jsonc", "source.json.comments")]
    [InlineData("html", "text.html.derivative")][InlineData("css", "source.css")][InlineData("scss", "source.css.scss")]
    [InlineData("ts", "source.ts")][InlineData("js", "source.js")][InlineData("json", "source.json")]
    [InlineData("xml", "text.xml")][InlineData("yaml", "source.yaml")][InlineData("md", "text.html.markdown")][InlineData("ini", "source.ini")][InlineData("sql", "source.sql")]
    public void CorrectGrammarLoadsInBothThemes(string extension, string scope)
    {
        Assert.Equal(scope, SyntaxCatalog.Scope("file." + extension));
        foreach (var theme in new[] { TextMateSharp.Grammars.ThemeName.LightPlus, TextMateSharp.Grammars.ThemeName.DarkPlus })
        {
            var options = new NoteixGrammarOptions(theme);
            var registry = new TextMateSharp.Registry.Registry(options);
            Assert.NotNull(registry.LoadGrammar(scope));
        }
    }
}
