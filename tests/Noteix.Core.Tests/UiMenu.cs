using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Desktop.Views;
namespace Noteix.Core.Tests;

/// <summary>Drives the application menu in headless tests.</summary>
public static class UiMenu
{
    public static MenuItem Item(MainWindow window, string header) =>
        window.BuildEditorMenu().Items.OfType<MenuItem>().Single(i => i.Header as string == header);
    public static void Invoke(MainWindow window, string header)
    {
        if (header is "Ustawienia…" or "O aplikacji…")
        {
            window.FindControl<Button>("AppMenuButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
            var name = header == "Ustawienia…" ? "Ustawienia" : "O aplikacji";
            window.GetVisualDescendants().OfType<Button>().First(b => Avalonia.Automation.AutomationProperties.GetName(b) == name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            return;
        }
        Item(window, header).RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
    }
}
