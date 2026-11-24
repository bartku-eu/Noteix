using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media;
using AvaloniaEdit;
using Noteix.Core;
using System.Globalization;
namespace Noteix.Desktop.Views;

public sealed class DocumentOverview : Control
{
    private TextEditor? editor;
    private int[] matches = [];
    private IReadOnlyList<LineDifference> differences = [];
    public void SetDifferences(IReadOnlyList<LineDifference> value) { differences = value; InvalidateVisual(); }
    
    private bool showText;
    public bool ShowText { get => showText; set { showText = value; Width = value ? 110 : 12; InvalidateVisual(); } }
    public DocumentOverview() { Width = 12; ClipToBounds = true; Cursor = new Cursor(StandardCursorType.Hand); }
    public void Attach(TextEditor source)
    {
        editor = source;
        source.TextChanged += (_, _) => { InvalidateVisual(); };
        source.TextArea.TextView.ScrollOffsetChanged += (_, _) => InvalidateVisual();
        source.TextArea.Caret.PositionChanged += (_, _) => InvalidateVisual();
    }
    public void SetMatches(int[] positions) { matches = positions; InvalidateVisual(); }
    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (editor is null || Bounds.Height <= 0) return;
        var count = Math.Max(1, editor.Document.LineCount);
        var height = Bounds.Height;
        var dark = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
        if (showText)
        {

            var stride = Math.Max(1, (int)Math.Ceiling(count / Math.Max(1, height / 2.5)));
            for (var i = 0; i < count; i += stride)
            {
                var line = editor.Document.GetLineByNumber(i + 1); var text = editor.Document.GetText(line.Offset, Math.Min(100, line.Length));
                var formatted = new FormattedText(text, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface("Consolas"), 2.5, new SolidColorBrush(dark ? Color.Parse("#9DB2D0") : Color.Parse("#58759C")));
                context.DrawText(formatted, new Point(3, i * height / count));
            }
            var first = Math.Clamp(editor.VerticalOffset / Math.Max(1, editor.FontSize * 1.4), 0, count - 1);
            var visible = Math.Max(1, editor.Bounds.Height / Math.Max(1, editor.FontSize * 1.4));
            if (editor.TextArea.TextView.VisualLinesValid && editor.TextArea.TextView.VisualLines.Count > 0)
            {
                var visual = editor.TextArea.TextView.VisualLines;
                first = visual[0].FirstDocumentLine.LineNumber - 1;
                visible = visual[^1].LastDocumentLine.LineNumber - first;
            }
            context.DrawRectangle(new SolidColorBrush(Color.Parse("#284A90E2")), new Pen(Brushes.SteelBlue, 1), new Rect(0, first * height / count, Width - 1, Math.Min(height - first * height / count, Math.Max(6, visible * height / count))));
        }
        foreach (var difference in differences)
            context.FillRectangle(difference.Kind switch { DifferenceKind.Added => Brushes.SeaGreen, DifferenceKind.Removed => Brushes.IndianRed, _ => Brushes.DarkGoldenrod }, new Rect(0, (difference.Line - 1) * height / count, 4, 3));
        foreach (var line in matches) context.FillRectangle(Brushes.Goldenrod, new Rect(Width - 7, (line - 1) * height / count, 6, 3));
    }
    protected override void OnPointerPressed(PointerPressedEventArgs e)
    {
        base.OnPointerPressed(e);
        if (editor is null || !e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        Navigate(e.GetPosition(this).Y); e.Pointer.Capture(this); e.Handled = true;
    }
    protected override void OnPointerMoved(PointerEventArgs e) { base.OnPointerMoved(e); if (e.Pointer.Captured == this) Navigate(e.GetPosition(this).Y); }
    protected override void OnPointerReleased(PointerReleasedEventArgs e) { base.OnPointerReleased(e); e.Pointer.Capture(null); }
    private void Navigate(double y) { if (editor is not null) { var line = Math.Clamp((int)(y / Math.Max(1, Bounds.Height) * editor.Document.LineCount) + 1, 1, editor.Document.LineCount); editor.ScrollToLine(line); } }
}

