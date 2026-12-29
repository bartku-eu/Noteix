using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;

namespace Noteix.Core.Tests;

public sealed class TabStripScrollTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-tab-scroll-" + Guid.NewGuid());
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public Fixture()
        {
            Directory.CreateDirectory(Root);
            Window = new MainWindow(new SettingsStore(Path.Combine(Root, "settings.json"))) { DataContext = VM };
            Window.Show(); Pump();
        }
        public void Pump() { Window.UpdateLayout(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public string F(string name) => Path.Combine(Root, name);
        public void OpenMany(int count)
        {
            for (var i = 0; i < count; i++) VM.OpenDocument(new DocumentBuffer());
            Pump();
        }
        public void Dispose()
        {
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace);
            Window.Close(); Directory.Delete(Root, true);
        }
    }

    private static ScrollViewer TabScroll(MainWindow window, ListBox list) =>
        list.GetVisualDescendants().OfType<ScrollViewer>().First();

    private static void Click(Button button)
    {
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    [AvaloniaFact]
    public async Task TabsAre180By36AndStripIs36Dip()
    {
        using var f = new Fixture();
        File.WriteAllText(f.F("one.txt"), "one");
        await f.Window.OpenPathAsync(f.F("one.txt")); f.Pump();
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var item = list.GetRealizedContainers().OfType<ListBoxItem>().Single();
        Assert.Equal(180, item.Bounds.Width, 1);
        Assert.Equal(36, item.Bounds.Height, 1);
        var card = item.GetVisualDescendants().OfType<Border>().First(b => b.BorderThickness == new Thickness(0, 0, 1, 0));
        Assert.Equal(36, card.Bounds.Height, 1);
        var strip = f.Window.FindControl<Border>("TabStripBorder")!;
        Assert.Equal(36, strip.Bounds.Height, 1);
        Assert.False(f.Window.FindControl<Button>("ScrollTabsLeftButton")!.IsEffectivelyVisible);
        Assert.False(f.Window.FindControl<Button>("ScrollTabsRightButton")!.IsEffectivelyVisible);
    }


    [AvaloniaFact]
    public async Task FolderProjectTabsUseScrollArrowsAndWheel()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        var project = f.F("Projekt");
        Directory.CreateDirectory(project);
        File.WriteAllText(Path.Combine(project, "one.txt"), "one");
        await f.Window.OpenFolderPathAsync(project);
        await f.Window.OpenPathAsync(Path.Combine(project, "one.txt")); f.Pump();
        var add = f.Window.FindControl<Button>("AddTabButton")!;
        for (var i = 0; i < 6; i++) { Click(add); f.Pump(); }
        var list = f.Window.FindControl<ListBox>("FolderTabsList")!;
        var scroll = TabScroll(f.Window, list);
        var left = f.Window.FindControl<Button>("ScrollTabsLeftButton")!;
        var right = f.Window.FindControl<Button>("ScrollTabsRightButton")!;
        Assert.True(left.IsEffectivelyVisible);
        Assert.True(right.IsEffectivelyVisible);
        Assert.True(scroll.Offset.X > 0);
        var before = scroll.Offset.X;
        var point = list.TranslatePoint(new Point(Math.Min(60, list.Bounds.Width / 2), list.Bounds.Height / 2), f.Window)!.Value;
        f.Window.MouseWheel(point, new Vector(-1, 0)); f.Pump();
        Assert.True(scroll.Offset.X < before);
    }

    [AvaloniaFact]
    public void ScrollArrowsAppearOnOverflowAndHideAfterWidening()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        f.OpenMany(6);
        var left = f.Window.FindControl<Button>("ScrollTabsLeftButton")!;
        var right = f.Window.FindControl<Button>("ScrollTabsRightButton")!;
        Assert.True(left.IsEffectivelyVisible);
        Assert.True(right.IsEffectivelyVisible);

        f.Window.Width = 1600; f.Pump();
        Assert.False(left.IsEffectivelyVisible);
        Assert.False(right.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public void ScrollArrowsMoveBy180DipsAndClampAtEnds()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        f.OpenMany(8);
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var scroll = TabScroll(f.Window, list);
        var left = f.Window.FindControl<Button>("ScrollTabsLeftButton")!;
        var right = f.Window.FindControl<Button>("ScrollTabsRightButton")!;
        var first = f.VM.Workspaces.First();
        f.VM.SelectedWorkspace = first; f.Pump();
        Assert.InRange(scroll.Offset.X, 0, 1);
        Assert.False(left.IsEnabled);
        Assert.True(right.IsEnabled);

        var before = scroll.Offset.X;
        Click(right); f.Pump();
        Assert.InRange(scroll.Offset.X - before, 179.5, 180.5);
        Assert.Same(first, f.VM.SelectedWorkspace);
        Assert.True(left.IsEnabled);

        Click(left); f.Pump();
        Assert.InRange(scroll.Offset.X, 0, 1);

        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        var guard = 0;
        while (right.IsEnabled && guard++ < 20)
        {
            Click(right); f.Pump();
        }
        Assert.False(right.IsEnabled);
        Assert.InRange(scroll.Offset.X, max - 1, max + 1);
        var atEnd = scroll.Offset.X;
        Click(left); f.Pump();
        Assert.InRange(atEnd - scroll.Offset.X, 179.5, 180.5);
    }

    [AvaloniaFact]
    public void WheelScrollsTabsWithoutSnappingActiveTabBack()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        f.OpenMany(8);
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var scroll = TabScroll(f.Window, list);
        var first = f.VM.Workspaces.First();
        f.VM.SelectedWorkspace = first; f.Pump();
        Assert.InRange(scroll.Offset.X, 0, 1);
        var point = list.TranslatePoint(new Point(Math.Min(60, list.Bounds.Width / 2), list.Bounds.Height / 2), f.Window)!.Value;

        f.Window.MouseWheel(point, new Vector(1, 0)); f.Pump();
        Assert.True(scroll.Offset.X > 0);
        Assert.Same(first, f.VM.SelectedWorkspace);
        var afterHorizontal = scroll.Offset.X;

        f.Window.MouseWheel(point, new Vector(0, -1)); f.Pump();
        Assert.True(scroll.Offset.X > afterHorizontal);
        Assert.Same(first, f.VM.SelectedWorkspace);
    }

    [AvaloniaFact]
    public void ActiveTabStaysVisibleAfterResizeAndClose()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        f.OpenMany(8);
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var scroll = TabScroll(f.Window, list);
        Assert.True(scroll.Offset.X > 0);
        f.Window.Width = 700; f.Pump();
        var selected = list.GetRealizedContainers().OfType<ListBoxItem>().Single(i => i.IsSelected);
        var left = selected.TranslatePoint(default, scroll)!.Value.X;
        Assert.True(left >= -0.5 && left + selected.Bounds.Width <= scroll.Viewport.Width + 0.5);

        var close = selected.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("tabX"));
        Click(close); f.Pump();
        selected = list.GetRealizedContainers().OfType<ListBoxItem>().Single(i => i.IsSelected);
        left = selected.TranslatePoint(default, scroll)!.Value.X;
        Assert.True(left >= -0.5 && left + selected.Bounds.Width <= scroll.Viewport.Width + 0.5);
    }
}
