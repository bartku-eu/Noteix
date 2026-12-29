using Avalonia;
using Avalonia.Controls;

namespace Noteix.Desktop.Views;

/// <summary>
/// Lays out the tab list and the new-tab button: the button follows the last
/// tab when the tabs fit, and stays directly after the visible strip when the
/// list is constrained and scrolls horizontally.
/// </summary>
public sealed class TabHeaderPanel : Panel
{
    protected override Size MeasureOverride(Size availableSize)
    {
        Control? list = null;
        Control? button = null;
        foreach (var child in Children)
        {
            if (!child.IsVisible) continue;
            if (list is null) list = child;
            else if (button is null) button = child;
        }

        var maxWidth = double.IsInfinity(availableSize.Width) ? double.PositiveInfinity : Math.Max(0, availableSize.Width);
        var height = 0d;
        var buttonWidth = 0d;

        if (button is not null)
        {
            button.Measure(new Size(double.PositiveInfinity, availableSize.Height));
            buttonWidth = button.DesiredSize.Width;
            height = Math.Max(height, button.DesiredSize.Height);
        }

        var listLimit = double.IsInfinity(maxWidth) ? double.PositiveInfinity : Math.Max(0, maxWidth - buttonWidth);
        var listWidth = 0d;
        if (list is not null)
        {
            list.Measure(new Size(listLimit, availableSize.Height));
            listWidth = list.DesiredSize.Width;
            if (!double.IsInfinity(listLimit)) listWidth = Math.Min(listWidth, listLimit);
            height = Math.Max(height, list.DesiredSize.Height);
        }

        var width = listWidth + buttonWidth;
        if (!double.IsInfinity(maxWidth)) width = Math.Min(width, maxWidth);
        return new Size(width, height);
    }

    protected override Size ArrangeOverride(Size finalSize)
    {
        Control? list = null;
        Control? button = null;
        foreach (var child in Children)
        {
            if (!child.IsVisible) continue;
            if (list is null) list = child;
            else if (button is null) button = child;
        }

        var buttonWidth = button?.DesiredSize.Width ?? 0;
        var listWidth = 0d;
        if (list is not null)
        {
            var limit = Math.Max(0, finalSize.Width - buttonWidth);
            listWidth = Math.Min(list.DesiredSize.Width, limit);
            list.Arrange(new Rect(0, 0, listWidth, finalSize.Height));
        }

        button?.Arrange(new Rect(listWidth, 0, buttonWidth, finalSize.Height));
        return finalSize;
    }
}
