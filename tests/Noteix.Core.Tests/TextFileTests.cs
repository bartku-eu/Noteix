using Noteix.Core;
using System.Text;
namespace Noteix.Core.Tests;

public sealed class TextFileTests
{
    [Theory]
    [InlineData(TextEncoding.Utf8)]
    [InlineData(TextEncoding.Utf8Bom)]
    [InlineData(TextEncoding.Utf16LE)]
    [InlineData(TextEncoding.Utf16BE)]
    [InlineData(TextEncoding.Windows1250)]
    public void PolishTextRoundTrips(TextEncoding encoding)
    {
        var text = "Zażółć gęślą jaźń\r\nDrugi wiersz\r\n";
        var bytes = TextCodec.Encode(text, encoding);
        var decoded = TextCodec.Decode(bytes);
        Assert.Equal(text, decoded.Text);
        Assert.Equal(encoding, decoded.Encoding);
        Assert.Equal(LineEnding.CrLf, decoded.LineEnding);
        Assert.Equal(bytes, TextCodec.Encode(decoded.Text, decoded.Encoding));
    }
    [Fact] public void AmbiguousAsciiIsMarkedAsGuess() => Assert.True(TextCodec.Decode("hello"u8.ToArray()).IsGuessed);
    [Fact] public void EmptyFileUsesUtf8() { var result = TextCodec.Decode([]); Assert.Equal("", result.Text); Assert.Equal(TextEncoding.Utf8, result.Encoding); }
    [Fact] public void BinaryIsRejected() => Assert.Throws<InvalidDataException>(() => TextCodec.Decode([1, 0, 2]));
    [Fact] public void InvalidForcedUtf8IsRejected() => Assert.Throws<DecoderFallbackException>(() => TextCodec.Decode([0xFF], TextEncoding.Utf8));
    [Fact] public void InvalidUtf16IsRejected() => Assert.Throws<DecoderFallbackException>(() => TextCodec.Decode([0xFF, 0xFE, 0x41]));
    [Fact] public void UnrepresentableCharacterIsNotSilentlyLost() => Assert.Throws<EncoderFallbackException>(() => TextCodec.Encode("😀", TextEncoding.Windows1250));
    [Theory]
    [InlineData("a\r\nb", LineEnding.CrLf)]
    [InlineData("a\nb", LineEnding.Lf)]
    [InlineData("a\rb", LineEnding.Cr)]
    [InlineData("a\r\nb\nc\r", LineEnding.Mixed)]
    public void DetectsLineEndings(string text, LineEnding expected) => Assert.Equal(expected, TextCodec.DetectLineEnding(text));
    [Theory]
    [InlineData(LineEnding.CrLf, "\r\n")]
    [InlineData(LineEnding.Lf, "\n")]
    [InlineData(LineEnding.Cr, "\r")]
    public void ExplicitConversionNormalizesMixedEndings(LineEnding ending, string separator) => Assert.Equal(string.Join(separator, "a", "b", "c", ""), TextCodec.NormalizeLines("a\r\nb\nc\r", ending));
    [Fact] public void LargeSingleLineRoundTrips() { var text = new string('x', 2_000_000); Assert.Equal(text, TextCodec.Decode(TextCodec.Encode(text, TextEncoding.Utf8)).Text); }
    [Fact]
    public async Task SavePreservesBytesAndLeavesNoTemporaryFile() => await InDirectory(async directory =>
    {
        var path = Path.Combine(directory, "plik żółć.txt");
        var bytes = TextCodec.Encode("a\r\nb\nc\r", TextEncoding.Utf16BE);
        await File.WriteAllBytesAsync(path, bytes);
        var store = new TextFileStore(); var loaded = await store.ReadAsync(path);
        await store.SaveAsync(path, loaded.Content.Text, loaded.Content.Encoding, loaded.Fingerprint);
        Assert.Equal(bytes, await File.ReadAllBytesAsync(path)); Assert.Single(Directory.GetFiles(directory));
    });
    [Fact]
    public async Task ExternalModificationBlocksSave() => await InDirectory(async directory =>
    {
        var path = Path.Combine(directory, "file.txt"); await File.WriteAllTextAsync(path, "original");
        var store = new TextFileStore(); var loaded = await store.ReadAsync(path);
        await File.WriteAllTextAsync(path, "external");
        await Assert.ThrowsAsync<FileConflictException>(() => store.SaveAsync(path, "mine", TextEncoding.Utf8, loaded.Fingerprint));
        Assert.Equal("external", await File.ReadAllTextAsync(path)); Assert.Single(Directory.GetFiles(directory));
    });
    [Fact]
    public async Task DeletedFileBlocksSave() => await InDirectory(async directory =>
    {
        var path = Path.Combine(directory, "file.txt"); await File.WriteAllTextAsync(path, "original");
        var store = new TextFileStore(); var loaded = await store.ReadAsync(path); File.Delete(path);
        await Assert.ThrowsAsync<FileConflictException>(() => store.SaveAsync(path, "mine", TextEncoding.Utf8, loaded.Fingerprint));
        Assert.False(File.Exists(path));
    });
    [Fact]
    public async Task ExistingDestinationRequiresFingerprint() => await InDirectory(async directory =>
    {
        var path = Path.Combine(directory, "file.txt"); await File.WriteAllTextAsync(path, "keep");
        await Assert.ThrowsAsync<FileConflictException>(() => new TextFileStore().SaveAsync(path, "new", TextEncoding.Utf8, null));
        Assert.Equal("keep", await File.ReadAllTextAsync(path));
    });
    [Fact]
    public async Task ReadOnlyFileIsNotModified() => await InDirectory(async directory =>
    {
        var path = Path.Combine(directory, "file.txt"); await File.WriteAllTextAsync(path, "keep");
        var store = new TextFileStore(); var loaded = await store.ReadAsync(path);
        File.SetAttributes(path, FileAttributes.ReadOnly);
        try { var error = await Record.ExceptionAsync(() => store.SaveAsync(path, "mine", TextEncoding.Utf8, loaded.Fingerprint)); Assert.True(error is IOException or UnauthorizedAccessException); Assert.Equal("keep", await File.ReadAllTextAsync(path)); Assert.Single(Directory.GetFiles(directory)); }
        finally { File.SetAttributes(path, FileAttributes.Normal); }
    });
    private static async Task InDirectory(Func<string, Task> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-file-tests-" + Guid.NewGuid()); Directory.CreateDirectory(directory);
        try { await action(directory); } finally { Directory.Delete(directory, true); }
    }
}
