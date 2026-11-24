using Avalonia;
using Avalonia.Media;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
using Noteix.Core;
namespace Noteix.Editor;

public sealed class DifferenceRenderer : IBackgroundRenderer
{
    private Dictionary<int, LineDifference> lines = [];
    private IReadOnlyList<DifferenceHunk> hunks = [];
    private bool right;
    private HashSet<int> emptyAnchors = [];
    public int SelectedIndex { get; set; } = -1;
    public int LineCount => lines.Count;
    public KnownLayer Layer => KnownLayer.Background;
    public void Set(IReadOnlyList<LineDifference> marks, IReadOnlyList<DifferenceHunk> blocks, bool rightSide)
    {
        lines = marks.ToDictionary(m => m.Line); hunks = blocks; right = rightSide;
        emptyAnchors = blocks.Where(h => (rightSide ? h.RightCount : h.LeftCount) == 0).Select(h => (rightSide ? h.RightStart : h.LeftStart) + 1).ToHashSet();
    }
    public void Draw(TextView view, DrawingContext context)
    {
        if (!view.VisualLinesValid) return;
        foreach (var visual in view.VisualLines)
        {
            var number = visual.FirstDocumentLine.LineNumber;
            var y = visual.VisualTop - view.ScrollOffset.Y;
            if (lines.TryGetValue(number, out var mark))
            {
                var color = mark.Kind switch { DifferenceKind.Added => Color.Parse("#297D55"), DifferenceKind.Removed => Color.Parse("#C84B58"), _ => Color.Parse("#B98A22") };
                context.FillRectangle(new SolidColorBrush(Color.FromArgb(42, color.R, color.G, color.B)), new Rect(0, y, view.Bounds.Width, visual.Height));
                context.FillRectangle(new SolidColorBrush(color), new Rect(0, y, 3, visual.Height));
                var line = view.Document.GetLineByNumber(number);
                var start = Math.Clamp(mark.Start, 0, line.Length); var length = Math.Min(mark.Length, line.Length - start);
                if (length > 0)
                    foreach (var rect in BackgroundGeometryBuilder.GetRectsForSegment(view, new TextSegment { StartOffset = line.Offset + start, Length = length }))
                        context.FillRectangle(new SolidColorBrush(Color.FromArgb(70, color.R, color.G, color.B)), rect);
            }
            if (emptyAnchors.Contains(number) || (number == view.Document.LineCount && emptyAnchors.Contains(number + 1)))
                context.FillRectangle(right ? Brushes.IndianRed : Brushes.SeaGreen, new Rect(0, y, view.Bounds.Width, 2));
            if (SelectedIndex >= 0 && SelectedIndex < hunks.Count)
            {
                var block = hunks[SelectedIndex]; var count = right ? block.RightCount : block.LeftCount;
                var anchor = Math.Clamp((right ? block.RightStart : block.LeftStart) + 1, 1, view.Document.LineCount);
                if (number >= anchor && number < anchor + Math.Max(1, count)) context.FillRectangle(Brushes.DodgerBlue, new Rect(3, y, 3, visual.Height));
            }
        }
    }
}
