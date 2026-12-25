using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private enum WindowDragMode { None, Move, Resize }
    private WindowDragMode windowDragMode;
    private int windowDragPointerId = -1;
    private PixelPoint windowDragStartPosition;
    private Point windowDragStartPointer;
    private double windowDragStartWidth, windowDragStartHeight;
    private WindowEdge windowDragEdge;

    private Point PointerScreenPosition(PointerEventArgs e)
    {
        var scale = RenderScaling;
        var point = e.GetPosition(this);
        return new Point(Position.X + point.X * scale, Position.Y + point.Y * scale);
    }

    private void InitializeTouchChrome()
    {
        AddHandler(PointerMovedEvent, WindowPointerMoved, RoutingStrategies.Tunnel);
        AddHandler(PointerReleasedEvent, WindowPointerReleased, RoutingStrategies.Tunnel);
        AddHandler(PointerCaptureLostEvent, (_, _) => EndWindowDrag(), RoutingStrategies.Tunnel);
        PropertyChanged += (_, change) => { if (change.Property == WindowStateProperty) ResizeGrips.IsVisible = WindowState == WindowState.Normal; };
        ResizeGrips.IsVisible = WindowState == WindowState.Normal;
    }

    private void BeginManualWindowDrag(PointerPressedEventArgs e, WindowDragMode mode, WindowEdge edge)
    {
        if (WindowState != WindowState.Normal || ioBusy) return;
        windowDragMode = mode; windowDragPointerId = e.Pointer.Id; windowDragEdge = edge;
        windowDragStartPosition = Position; windowDragStartPointer = PointerScreenPosition(e);
        windowDragStartWidth = double.IsNaN(Width) ? Bounds.Width : Width;
        windowDragStartHeight = double.IsNaN(Height) ? Bounds.Height : Height;
        e.Pointer.Capture(this);
        e.Handled = true;
    }

    private void WindowPointerMoved(object? sender, PointerEventArgs e)
    {
        if (windowDragMode == WindowDragMode.None || e.Pointer.Id != windowDragPointerId) return;
        var current = PointerScreenPosition(e);
        var dx = current.X - windowDragStartPointer.X;
        var dy = current.Y - windowDragStartPointer.Y;
        if (windowDragMode == WindowDragMode.Move)
        {
            Position = new PixelPoint(windowDragStartPosition.X + (int)Math.Round(dx), windowDragStartPosition.Y + (int)Math.Round(dy));
            e.Handled = true;
            return;
        }
        var scale = RenderScaling;
        var minW = Math.Max(120, MinWidth) * scale; var minH = Math.Max(120, MinHeight) * scale;
        var startW = windowDragStartWidth * scale; var startH = windowDragStartHeight * scale;
        var west = windowDragEdge is WindowEdge.West or WindowEdge.NorthWest or WindowEdge.SouthWest;
        var east = windowDragEdge is WindowEdge.East or WindowEdge.NorthEast or WindowEdge.SouthEast;
        var north = windowDragEdge is WindowEdge.North or WindowEdge.NorthWest or WindowEdge.NorthEast;
        var south = windowDragEdge is WindowEdge.South or WindowEdge.SouthWest or WindowEdge.SouthEast;
        var newW = east ? startW + dx : west ? startW - dx : startW;
        var newH = south ? startH + dy : north ? startH - dy : startH;
        newW = Math.Max(minW, newW); newH = Math.Max(minH, newH);
        var newX = windowDragStartPosition.X + (west ? startW - newW : 0);
        var newY = windowDragStartPosition.Y + (north ? startH - newH : 0);
        Width = newW / scale; Height = newH / scale;
        Position = new PixelPoint((int)Math.Round(newX), (int)Math.Round(newY));
        e.Handled = true;
    }

    private void WindowPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (windowDragMode == WindowDragMode.None || e.Pointer.Id != windowDragPointerId) return;
        e.Pointer.Capture(null);
        EndWindowDrag();
        e.Handled = true;
    }

    private void EndWindowDrag()
    {
        windowDragMode = WindowDragMode.None; windowDragPointerId = -1;
    }

    private void ResizeGripPressed(object? sender, PointerPressedEventArgs e)
    {
        if (sender is not Control { Tag: string name } || !Enum.TryParse<WindowEdge>(name, out var edge)) return;
        if (WindowState != WindowState.Normal) return;
        if (e.Pointer.Type == PointerType.Mouse) { BeginResizeDrag(edge, e); e.Handled = true; return; }
        BeginManualWindowDrag(e, WindowDragMode.Resize, edge);
    }
}
