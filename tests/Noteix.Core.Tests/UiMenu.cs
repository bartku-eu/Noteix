using Avalonia.Controls;
using Avalonia.Interactivity;
using Noteix.Desktop.Views;
namespace Noteix.Core.Tests;

/// <summary>Drives the application menu in headless tests.</summary>
public static class UiMenu
{
    public static MenuItem Item(MainWindow window, string header) =>
        window.BuildEditorMenu().Items.OfType<MenuItem>().Single(i => i.Header as string == header);
    public static void Invoke(MainWindow window, string header) => Item(window, header).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
}
