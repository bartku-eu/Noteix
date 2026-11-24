using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Editor.Tests;
public sealed class RecoveryBufferTests
{
    [Fact] public void RecoveryRetainsSavedBaselineEncodingAndDirtyState()
    {
        var original = new DocumentBuffer(new("C:/test.cs", new("saved", TextEncoding.Utf8, false, LineEnding.CrLf), "hash"));
        original.Document.Text = "recovered"; original.Encoding = TextEncoding.Utf16LE;
        var recovered = DocumentBuffer.Recover(original.Snapshot(true));
        Assert.True(recovered.IsModified); Assert.Equal("hash", recovered.Fingerprint); Assert.Equal("saved", recovered.SavedText); Assert.Equal(TextEncoding.Utf16LE, recovered.Encoding);
        recovered.Document.Text = "saved"; recovered.Encoding = TextEncoding.Utf8; Assert.False(recovered.IsModified);
    }
    [Fact] public void IncrementalEndingsAgreeAfterRandomEditsAndUndo()
    {
        var buffer = new DocumentBuffer(); var random = new Random(19); var pieces = new[] { "x", "\r", "\n", "\r\n", "é😀", "" };
        for (var i = 0; i < 1500; i++)
        {
            var offset = random.Next(buffer.Document.TextLength + 1); var removed = random.Next(Math.Min(5, buffer.Document.TextLength - offset) + 1);
            buffer.Document.Replace(offset, removed, pieces[random.Next(pieces.Length)]);
            Assert.Equal(TextCodec.DetectLineEnding(buffer.Document.Text), buffer.LineEnding);
            if (i % 7 == 0 && buffer.Document.UndoStack.CanUndo) { buffer.Document.UndoStack.Undo(); Assert.Equal(TextCodec.DetectLineEnding(buffer.Document.Text), buffer.LineEnding); }
        }
    }
}
