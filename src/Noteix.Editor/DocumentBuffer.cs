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
    private int crlf, lf, cr;
    private (int Start, int End, int CrLf, int Lf, int Cr) beforeChange;
    private string? externalMessage;
    public string? ExternalMessage { get => externalMessage; set => SetProperty(ref externalMessage, value); }
    public string SavedText => savedText;
    public TextEncoding SavedEncoding => savedEncoding;
    public string SessionId { get; } = Guid.NewGuid().ToString("N");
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
    public LineEnding LineEnding => (crlf > 0 ? 1 : 0) + (lf > 0 ? 1 : 0) + (cr > 0 ? 1 : 0) > 1 ? LineEnding.Mixed : lf > 0 ? LineEnding.Lf : cr > 0 ? LineEnding.Cr : LineEnding.CrLf;
    public bool IsCode => SyntaxCatalog.IsCode(Path);

    public DocumentBuffer(LoadedText? loaded = null)
    {
        Path = loaded?.Path;
        Fingerprint = loaded?.Fingerprint;
        IsGuessed = loaded?.Content.IsGuessed ?? false;
        savedText = loaded?.Content.Text ?? "";
        savedEncoding = encoding = loaded?.Content.Encoding ?? TextEncoding.Utf8;
        Document = new TextDocument(savedText);
        (crlf, lf, cr) = CountEndings(0, Document.TextLength);
        Document.Changing += (_, e) =>
        {
            var start = Math.Max(0, e.Offset - 1); var end = Math.Min(Document.TextLength, e.Offset + e.RemovalLength + 1);
            var counts = CountEndings(start, end); beforeChange = (start, end, counts.Item1, counts.Item2, counts.Item3);
        };
        Document.Changed += (_, e) =>
        {
            var counts = CountEndings(beforeChange.Start, beforeChange.End + e.InsertionLength - e.RemovalLength);
            crlf += counts.Item1 - beforeChange.CrLf; lf += counts.Item2 - beforeChange.Lf; cr += counts.Item3 - beforeChange.Cr;
        };
        Document.TextChanged += (_, _) => Notify();
    }
    private void Notify()
    {
        isModified = Document.TextLength != savedText.Length || encoding != savedEncoding || Document.Text != savedText;
        OnPropertyChanged(nameof(IsModified)); OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(LineEnding)); OnPropertyChanged(nameof(IsGuessed));
    }
    private (int, int, int) CountEndings(int start, int end)
    {
        var pairs = 0; var singles = 0; var returns = 0;
        for (var i = start; i < Math.Min(end, Document.TextLength); i++)
        {
            var value = Document.GetCharAt(i);
            if (value == '\r') { if (i + 1 < Document.TextLength && Document.GetCharAt(i + 1) == '\n') pairs++; else returns++; }
            else if (value == '\n' && (i == 0 || Document.GetCharAt(i - 1) != '\r')) singles++;
        }
        return (pairs, singles, returns);
    }
    public SessionDocument Snapshot(bool recoverText) => new(SessionId, Path, recoverText ? Document.Text : null, recoverText ? savedText : null, Encoding, savedEncoding, Fingerprint, IsGuessed);
    public static DocumentBuffer Recover(SessionDocument value)
    {
        var buffer = new DocumentBuffer(); buffer.Path = value.Path; buffer.Fingerprint = value.Fingerprint;
        buffer.savedText = value.SavedText ?? ""; buffer.savedEncoding = value.SavedEncoding; buffer.encoding = value.Encoding; buffer.IsGuessed = value.IsGuessed;
        buffer.Document.Text = value.Text ?? ""; buffer.Document.UndoStack.ClearAll(); buffer.Notify(); return buffer;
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
        ExternalMessage = null; Fingerprint = loaded.Fingerprint; IsGuessed = loaded.Content.IsGuessed;
        Document.Replace(0, Document.TextLength, savedText); Document.UndoStack.ClearAll();
        OnPropertyChanged(nameof(Encoding)); Notify();
    }
    public void AcceptSave(string path, string fingerprint, string text, TextEncoding savedAsEncoding)
    {
        Path = System.IO.Path.GetFullPath(path); Fingerprint = fingerprint;
        savedText = text; savedEncoding = savedAsEncoding;
        IsGuessed = false; ExternalMessage = null;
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
