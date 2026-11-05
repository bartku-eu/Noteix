using System.Security.Cryptography;
using System.Text;

namespace Noteix.Core;

public enum TextEncoding { Utf8, Utf8Bom, Utf16LE, Utf16BE, Windows1250 }
public enum LineEnding { CrLf, Lf, Cr, Mixed }
public sealed record DecodedText(string Text, TextEncoding Encoding, bool IsGuessed, LineEnding LineEnding);
public sealed record LoadedText(string Path, DecodedText Content, string Fingerprint);

public static class TextCodec
{
    static TextCodec() => Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    public static Encoding GetEncoding(TextEncoding kind) => kind switch
    {
        TextEncoding.Utf8 => new UTF8Encoding(false, true),
        TextEncoding.Utf8Bom => new UTF8Encoding(true, true),
        TextEncoding.Utf16LE => new UnicodeEncoding(false, true, true),
        TextEncoding.Utf16BE => new UnicodeEncoding(true, true, true),
        TextEncoding.Windows1250 => Encoding.GetEncoding(1250, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
    public static DecodedText Decode(byte[] bytes, TextEncoding? forced = null)
    {
        var kind = forced ?? TextEncoding.Utf8;
        var skip = 0;
        var guessed = forced is null;
        if (bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE, 0, 0 }) || bytes.AsSpan().StartsWith(new byte[] { 0, 0, 0xFE, 0xFF }))
            throw new InvalidDataException("UTF-32 nie jest jeszcze obsługiwane.");
        if (bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF })) { if (forced is null) kind = TextEncoding.Utf8Bom; if (kind is TextEncoding.Utf8 or TextEncoding.Utf8Bom) skip = 3; guessed = false; }
        else if (bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE })) { if (forced is null) kind = TextEncoding.Utf16LE; if (kind == TextEncoding.Utf16LE) skip = 2; guessed = false; }
        else if (bytes.AsSpan().StartsWith(new byte[] { 0xFE, 0xFF })) { if (forced is null) kind = TextEncoding.Utf16BE; if (kind == TextEncoding.Utf16BE) skip = 2; guessed = false; }
        string text;
        try { text = GetEncoding(kind).GetString(bytes, skip, bytes.Length - skip); }
        catch (DecoderFallbackException) when (forced is null && skip == 0)
        {
            kind = TextEncoding.Windows1250;
            text = GetEncoding(kind).GetString(bytes);
        }
        if (text.Contains('\0')) throw new InvalidDataException("Plik zawiera dane binarne lub wymaga ręcznego wyboru kodowania.");
        return new(text, kind, guessed, DetectLineEnding(text));
    }
    public static byte[] Encode(string text, TextEncoding encoding)
    {
        var codec = GetEncoding(encoding);
        return [.. codec.GetPreamble(), .. codec.GetBytes(text)];
    }
    public static LineEnding DetectLineEnding(string text)
    {
        var crlf = false; var lf = false; var cr = false;
        for (var i = 0; i < text.Length; i++)
        {
            if (text[i] == '\r') { if (i + 1 < text.Length && text[i + 1] == '\n') { crlf = true; i++; } else cr = true; }
            else if (text[i] == '\n') lf = true;
        }
        if ((crlf ? 1 : 0) + (lf ? 1 : 0) + (cr ? 1 : 0) > 1) return LineEnding.Mixed;
        return lf ? LineEnding.Lf : cr ? LineEnding.Cr : LineEnding.CrLf;
    }
    public static string NormalizeLines(string text, LineEnding ending) => ending switch
    {
        LineEnding.CrLf => text.ReplaceLineEndings("\r\n"),
        LineEnding.Lf => text.ReplaceLineEndings("\n"),
        LineEnding.Cr => text.ReplaceLineEndings("\r"),
        _ => text
    };
}

public sealed class FileConflictException(string path) : IOException($"Plik „{System.IO.Path.GetFileName(path)}” został zmieniony lub usunięty poza Noteix. Zapisz kopię przez „Zapisz jako” albo otwórz plik ponownie.");

public sealed class TextFileStore
{
    public static string Fingerprint(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes));
    public async Task<LoadedText> ReadAsync(string path, TextEncoding? encoding = null)
    {
        path = Path.GetFullPath(path);
        var bytes = await File.ReadAllBytesAsync(path);
        return new(path, TextCodec.Decode(bytes, encoding), Fingerprint(bytes));
    }
    // expectedFingerprint == null requires a new destination: never silently overwrite an existing file.
    public async Task<string> SaveAsync(string path, string text, TextEncoding encoding, string? expectedFingerprint)
    {
        path = Path.GetFullPath(path);
        var bytes = TextCodec.Encode(text, encoding);
        await CheckDestination(path, expectedFingerprint);
        var temporary = Path.Combine(Path.GetDirectoryName(path)!, ".noteix-" + Guid.NewGuid().ToString("N") + ".tmp");
        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(bytes);
                await stream.FlushAsync();
                stream.Flush(true);
            }
            await CheckDestination(path, expectedFingerprint);
            if (expectedFingerprint is null) File.Move(temporary, path, false);
            else File.Replace(temporary, path, null);
            return Fingerprint(bytes);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
    private static async Task CheckDestination(string path, string? expected)
    {
        if (expected is null)
        {
            if (File.Exists(path)) throw new FileConflictException(path);
            return;
        }
        try { if (Fingerprint(await File.ReadAllBytesAsync(path)) != expected) throw new FileConflictException(path); }
        catch (FileNotFoundException) { throw new FileConflictException(path); }
    }
}
