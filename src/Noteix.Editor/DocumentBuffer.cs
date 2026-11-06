using AvaloniaEdit.Document;
using CommunityToolkit.Mvvm.ComponentModel;
using Noteix.Core;

namespace Noteix.Editor;

public sealed class DocumentBuffer : ObservableObject
{
    private string savedText;
    private TextEncoding savedEncoding;
    private TextEncoding encoding;
    private bool isModified;
    private LineEnding lineEnding;
    public TextDocument Document { get; }
    public string? Path { get; private set; }
    public string? Fingerprint { get; private set; }
    public bool IsGuessed { get; private set; }
    public int CaretOffset { get; set; }
    public double ScrollOffset { get; set; }
    public string Title => (Path is null ? "Bez nazwy" : System.IO.Path.GetFileName(Path)) + (IsModified ? " •" : "");
    public bool IsModified => isModified;
    public TextEncoding Encoding
    {
        get => encoding;
        set { if (value == encoding && !IsGuessed) return; SetProperty(ref encoding, value); IsGuessed = false; Notify(); }
    }
    public LineEnding LineEnding => lineEnding;
    public bool IsCode => SyntaxCatalog.IsCode(Path);

    public DocumentBuffer(LoadedText? loaded = null)
    {
        Path = loaded?.Path;
        Fingerprint = loaded?.Fingerprint;
        IsGuessed = loaded?.Content.IsGuessed ?? false;
        savedText = loaded?.Content.Text ?? "";
        savedEncoding = encoding = loaded?.Content.Encoding ?? TextEncoding.Utf8;
        Document = new TextDocument(savedText);
        lineEnding = TextCodec.DetectLineEnding(savedText);
        Document.TextChanged += (_, _) => Notify();
    }
    private void Notify()
    {
        var text = Document.Text;
        isModified = text != savedText || encoding != savedEncoding;
        lineEnding = TextCodec.DetectLineEnding(text);
        OnPropertyChanged(nameof(IsModified)); OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(LineEnding)); OnPropertyChanged(nameof(IsGuessed));
    }
    public void ConvertLines(LineEnding ending)
    {
        if (ending == LineEnding.Mixed) return;
        Document.Replace(0, Document.TextLength, TextCodec.NormalizeLines(Document.Text, ending));
    }
    public void Relocate(string path)
    {
        Path = System.IO.Path.GetFullPath(path); OnPropertyChanged(nameof(Path)); OnPropertyChanged(nameof(IsCode)); Notify();
    }
    public void Reload(LoadedText loaded)
    {
        savedText = loaded.Content.Text; savedEncoding = encoding = loaded.Content.Encoding;
        Fingerprint = loaded.Fingerprint; IsGuessed = loaded.Content.IsGuessed;
        Document.Replace(0, Document.TextLength, savedText); Document.UndoStack.ClearAll();
        OnPropertyChanged(nameof(Encoding)); Notify();
    }
    public void AcceptSave(string path, string fingerprint, string text, TextEncoding savedAsEncoding)
    {
        Path = System.IO.Path.GetFullPath(path); Fingerprint = fingerprint;
        savedText = text; savedEncoding = savedAsEncoding;
        IsGuessed = false;
        OnPropertyChanged(nameof(Path)); OnPropertyChanged(nameof(IsCode)); Notify();
    }
}

public sealed class DocumentRegistry
{
    private readonly Dictionary<string, DocumentBuffer> buffers = new(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
    public DocumentBuffer? Find(string path) => buffers.GetValueOrDefault(System.IO.Path.GetFullPath(path));
    public DocumentBuffer Open(LoadedText file)
    {
        if (Find(file.Path) is { } existing) return existing;
        var buffer = new DocumentBuffer(file); buffers[file.Path] = buffer; return buffer;
    }
    public void RegisterSave(DocumentBuffer buffer, string path)
    {
        path = System.IO.Path.GetFullPath(path);
        if (Find(path) is { } other && other != buffer) throw new InvalidOperationException("Ten plik jest już otwarty w innej karcie.");
        foreach (var key in buffers.Where(pair => pair.Value == buffer).Select(pair => pair.Key).ToArray()) buffers.Remove(key);
        buffers[path] = buffer;
    }
    public void Release(DocumentBuffer buffer)
    {
        foreach (var key in buffers.Where(pair => pair.Value == buffer).Select(pair => pair.Key).ToArray()) buffers.Remove(key);
    }
}
