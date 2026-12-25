using Avalonia;
using Avalonia.Media;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;

namespace Noteix.Editor;

/// <summary>Draws vertical indentation guides from each line's leading whitespace.</summary>
public sealed class IndentGuideRenderer : IBackgroundRenderer
{
    public bool Enabled { get; set; } = true;
    public int IndentSize { get; set; } = 4;
    public IBrush LineBrush { get; set; } = new SolidColorBrush(Color.FromArgb(60, 100, 120, 150));
    public KnownLayer Layer => KnownLayer.Background;

    public void Draw(TextView view, DrawingContext context)
    {
        if (!Enabled || !view.VisualLinesValid || view.Document is null) return;
        var pen = new Pen(LineBrush, 1);
        foreach (var visual in view.VisualLines)
        {
            var line = visual.FirstDocumentLine;
            if (line.Length == 0) continue;
            var limit = Math.Min(line.Length, 600);
            var text = view.Document.GetText(line.Offset, limit);
            var chars = 0; var columns = 0;
            foreach (var ch in text)
            {
                if (ch == ' ') { chars++; columns++; }
                else if (ch == '\t') { chars++; columns += IndentSize - (columns % IndentSize); }
                else break;
            }
            if (columns < IndentSize || chars == 0) continue;
            Rect? first = null;
            foreach (var rect in BackgroundGeometryBuilder.GetRectsForSegment(view, new TextSegment { StartOffset = line.Offset, Length = chars })) { first = rect; break; }
            if (first is not { } area || area.Width <= 0) continue;
            var top = visual.VisualTop - view.ScrollOffset.Y;
            for (var level = IndentSize; level < columns; level += IndentSize)
            {
                var x = Math.Round(area.X + area.Width * level / columns) + 0.5;
                context.DrawLine(pen, new Point(x, top), new Point(x, top + visual.Height));
            }
        }
    }
}

/// <summary>Highlights the matching bracket pair around the caret.</summary>
public sealed class BracketHighlightRenderer : IBackgroundRenderer
{
    public bool Enabled { get; set; } = true;
    public int CaretOffset { get; set; }
    public IBrush Brush { get; set; } = new SolidColorBrush(Color.FromArgb(90, 90, 150, 255));
    public KnownLayer Layer => KnownLayer.Selection;

    public void Draw(TextView view, DrawingContext context)
    {
        if (!Enabled || view.Document is null || !view.VisualLinesValid) return;
        var document = view.Document;
        var text = document.Text;
        if (text.Length == 0) return;
        var offset = Math.Clamp(CaretOffset, 0, text.Length);
        var left = -1; var right = -1;
        if (offset < text.Length && IsBracket(text[offset])) TryMatch(text, offset, out left, out right);
        if (left < 0 && offset > 0 && IsBracket(text[offset - 1])) TryMatch(text, offset - 1, out left, out right);
        if (left < 0 || right < 0) return;
        foreach (var target in new[] { left, right })
            foreach (var rect in BackgroundGeometryBuilder.GetRectsForSegment(view, new TextSegment { StartOffset = target, Length = 1 }))
                context.FillRectangle(Brush, rect);
    }

    private static bool IsBracket(char ch) => ch is '(' or ')' or '[' or ']' or '{' or '}';

    private static void TryMatch(string text, int index, out int left, out int right)
    {
        left = right = -1;
        var ch = text[index];
        if (ch is '(' or '[' or '{')
        {
            var close = ch switch { '(' => ')', '[' => ']', _ => '}' };
            var depth = 0;
            for (var i = index; i < text.Length; i++)
            {
                if (text[i] == ch) depth++;
                else if (text[i] == close && --depth == 0) { left = index; right = i; return; }
            }
        }
        else
        {
            var open = ch switch { ')' => '(', ']' => '[', _ => '{' };
            var depth = 0;
            for (var i = index; i >= 0; i--)
            {
                if (text[i] == ch) depth++;
                else if (text[i] == open && --depth == 0) { left = i; right = index; return; }
            }
        }
    }
}
