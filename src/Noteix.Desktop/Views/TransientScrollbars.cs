using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
namespace Noteix.Desktop.Views;

public sealed class TransientScrollbars : IDisposable
{
    private sealed class Entry(ScrollViewer viewer)
    {
        public ScrollViewer Viewer = viewer;
        public DateTimeOffset Until;
        public bool Hover;
    }
    private readonly Window window;
    private readonly Dictionary<ScrollViewer, Entry> entries = [];
    private readonly DispatcherTimer timer = new() { Interval = TimeSpan.FromMilliseconds(120) };
    private DateTimeOffset discovered;
    private bool dragging;
    private bool disposed;
    public TransientScrollbars(Window owner)
    {
        window = owner; owner.Opened += Opened; owner.Closed += Closed; owner.PointerExited += Exited;
        owner.AddHandler(InputElement.PointerWheelChangedEvent, Wheel, RoutingStrategies.Tunnel, true);
        owner.AddHandler(InputElement.PointerMovedEvent, Move, RoutingStrategies.Tunnel, true);
        owner.AddHandler(InputElement.PointerPressedEvent, Press, RoutingStrategies.Tunnel, true);
        owner.AddHandler(InputElement.PointerReleasedEvent, Release, RoutingStrategies.Tunnel, true);
        timer.Tick += Tick;
    }
    private void Opened(object? sender, EventArgs e) => Discover();
    private void Closed(object? sender, EventArgs e) => Dispose();
    private void Discover()
    {
        discovered = DateTimeOffset.UtcNow;
        foreach (var viewer in window.GetVisualDescendants().OfType<ScrollViewer>()) Ensure(viewer);
    }
    private Entry Ensure(ScrollViewer viewer)
    {
        if (entries.TryGetValue(viewer, out var entry)) return entry;
        entries[viewer] = entry = new(viewer); viewer.ScrollChanged += Scrolled; SetOpacity(entry, 0); return entry;
    }
    private static IEnumerable<ScrollBar> Bars(Entry entry) => entry.Viewer.GetVisualDescendants().OfType<ScrollBar>().Where(bar => bar.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault() == entry.Viewer);
    private static void SetOpacity(Entry entry, double opacity) { foreach (var bar in Bars(entry)) bar.Opacity = opacity; }
    private void Reveal(Entry entry) { entry.Until = DateTimeOffset.UtcNow.AddMilliseconds(950); SetOpacity(entry, 1); timer.Start(); }
    private void Scrolled(object? sender, ScrollChangedEventArgs e) { if (sender is ScrollViewer viewer && (e.OffsetDelta.X != 0 || e.OffsetDelta.Y != 0)) Reveal(Ensure(viewer)); }
    private void Wheel(object? sender, PointerWheelEventArgs e)
    {
        if (e.Source is not Visual source) return;
        var viewer = source as ScrollViewer ?? source.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault(); if (viewer is not null) Reveal(Ensure(viewer));
    }
    private void Move(object? sender, PointerEventArgs e)
    {
        if (DateTimeOffset.UtcNow - discovered > TimeSpan.FromSeconds(1)) Discover();
        foreach (var entry in entries.Values)
        {
            var p = e.GetPosition(entry.Viewer); var bounds = entry.Viewer.Bounds;
            entry.Hover = entry.Viewer.IsEffectivelyVisible && p.X >= 0 && p.Y >= 0 && p.X <= bounds.Width && p.Y <= bounds.Height &&
                ((p.X >= bounds.Width - 24 && entry.Viewer.Extent.Height > entry.Viewer.Viewport.Height + 1) || (p.Y >= bounds.Height - 24 && entry.Viewer.Extent.Width > entry.Viewer.Viewport.Width + 1));
            if (entry.Hover) Reveal(entry);
        }
    }
    private void Press(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is not Visual visual || !visual.GetVisualAncestors().Any(v => v is ScrollBar)) return;
        dragging = true; if (visual.GetVisualAncestors().OfType<ScrollViewer>().FirstOrDefault() is { } viewer) Reveal(Ensure(viewer));
    }
    private void Exited(object? sender, PointerEventArgs e) { foreach (var entry in entries.Values) entry.Hover = false; timer.Start(); }
    private void Release(object? sender, PointerReleasedEventArgs e) { dragging = false; foreach (var entry in entries.Values.Where(v => v.Hover)) Reveal(entry); }
    private void Tick(object? sender, EventArgs e)
    {
        if (dragging) return; var visible = false;
        foreach (var entry in entries.Values)
        {
            var keep = entry.Hover || entry.Until > DateTimeOffset.UtcNow; SetOpacity(entry, keep ? 1 : 0); visible |= keep;
        }
        if (!visible) timer.Stop();
    }
    public void Dispose()
    {
        if (disposed) return; disposed = true; timer.Stop(); timer.Tick -= Tick;
        foreach (var entry in entries.Values) entry.Viewer.ScrollChanged -= Scrolled; entries.Clear();
        window.Opened -= Opened; window.Closed -= Closed; window.PointerExited -= Exited;
        window.RemoveHandler(InputElement.PointerWheelChangedEvent, Wheel); window.RemoveHandler(InputElement.PointerMovedEvent, Move);
        window.RemoveHandler(InputElement.PointerPressedEvent, Press); window.RemoveHandler(InputElement.PointerReleasedEvent, Release);
    }
}
