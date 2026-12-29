using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Editor;
using Noteix.Desktop.Views;
namespace Noteix.Core.Tests;

public sealed class ProjectTabsTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-project-tabs-" + Guid.NewGuid());
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public string DirA { get; }
        public string DirB { get; }
        public Fixture()
        {
            DirA = Path.Combine(Root, "ProjektA"); DirB = Path.Combine(Root, "ProjektB");
            Directory.CreateDirectory(DirA); Directory.CreateDirectory(DirB);
            File.WriteAllText(Path.Combine(DirA, "a1.txt"), "a1");
            File.WriteAllText(Path.Combine(DirA, "a2.txt"), "a2");
            File.WriteAllText(Path.Combine(DirB, "b1.txt"), "b1");
            File.WriteAllText(Path.Combine(Root, "luźny.txt"), "loose");
            Window = new MainWindow(new SettingsStore(Path.Combine(Root, "settings.json"))) { DataContext = VM };
            Window.Show(); Pump();
        }
        public void Pump() { Window.UpdateLayout(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public string F(string name) => Path.Combine(Root, name);
        public void Dispose()
        {
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace);
            Window.Close(); Directory.Delete(Root, true);
        }
    }

    [AvaloniaFact]
    public async Task SingleFilesUseLooseTabsWithoutSidebar()
    {
        using var f = new Fixture();
        await f.Window.OpenPathAsync(f.F("luźny.txt")); f.Pump();
        Assert.False(f.VM.SelectedWorkspace!.IsFolder);
        Assert.False(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
        await f.Window.OpenPathAsync(Path.Combine(f.DirA, "a1.txt")); f.Pump();
        Assert.Equal(2, f.VM.LooseWorkspaces.Count);
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        Assert.True(list.IsVisible);
        Assert.Equal(2, list.GetRealizedContainers().OfType<ListBoxItem>().Count());
    }

    [AvaloniaFact]
    public async Task FolderProjectOpensFilesInTabsAndAllowsExternalAndNewTabs()
    {
        using var f = new Fixture();
        await f.Window.OpenFolderPathAsync(f.DirA); await f.Window.OpenPathAsync(Path.Combine(f.DirA, "a1.txt")); f.Pump();
        var project = f.VM.SelectedWorkspace!;
        Assert.True(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
        var tabs = f.Window.FindControl<ListBox>("FolderTabsList")!;
        Assert.True(tabs.IsVisible);
        Assert.Single(project.OpenTabs);
        await f.Window.OpenPathAsync(Path.Combine(f.DirA, "a2.txt")); f.Pump();
        Assert.Equal(2, project.OpenTabs.Count);
        await f.Window.OpenPathAsync(f.F("luźny.txt")); f.Pump();
        Assert.Equal(3, project.OpenTabs.Count);
        f.Window.FindControl<Button>("AddTabButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Equal(4, project.OpenTabs.Count);
        Assert.Null(project.Buffer!.Path);
        var close = tabs.GetRealizedContainers().OfType<ListBoxItem>().Last().GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("tabX"));
        close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Equal(3, project.OpenTabs.Count);
        Assert.Empty(f.VM.LooseWorkspaces);
    }

    [AvaloniaFact]
    public async Task SwitchingProjectsSwitchesVisibleTabSet()
    {
        using var f = new Fixture();
        await f.Window.OpenFolderPathAsync(f.DirA); await f.Window.OpenPathAsync(Path.Combine(f.DirA, "a1.txt")); f.Pump();
        var projectA = f.VM.SelectedWorkspace!;
        await f.Window.OpenFolderPathAsync(f.DirB); await f.Window.OpenPathAsync(Path.Combine(f.DirB, "b1.txt")); f.Pump();
        var projectB = f.VM.SelectedWorkspace!;
        Assert.NotSame(projectA, projectB);
        f.VM.SelectedWorkspace = projectA; f.Pump();
        var tabs = f.Window.FindControl<ListBox>("FolderTabsList")!;
        Assert.Single(tabs.GetRealizedContainers().OfType<ListBoxItem>());
        Assert.Equal("a1.txt", projectA.ActiveTab!.Title);
        f.VM.SelectedWorkspace = projectB; f.Pump();
        Assert.Equal("b1.txt", projectB.ActiveTab!.Title);
        f.VM.SwitchToLoose(); f.Pump();
        Assert.False(f.VM.SelectedWorkspace!.IsFolder);
        Assert.False(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
    }

    [AvaloniaFact]
    public void TopSearchExpandsOnTheRightAndCtrlKOpensIt()
    {
        using var f = new Fixture(); f.Window.Width = 1280; f.Pump();
        var panel = f.Window.FindControl<Border>("TopSearchPanel")!;
        var button = f.Window.FindControl<Button>("TopSearchButton")!;
        Assert.False(panel.IsVisible);
        Assert.True(button.IsVisible);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.True(panel.IsVisible);
        Assert.False(button.IsVisible);
        var x = panel.TranslatePoint(default, f.Window)!.Value.X;
        Assert.True(x > f.Window.Bounds.Width / 2);
        f.Window.KeyPressQwerty(PhysicalKey.Escape, RawInputModifiers.None); f.Pump();
        Assert.False(panel.IsVisible);
        Assert.True(button.IsVisible);
        f.Window.KeyPressQwerty(PhysicalKey.K, RawInputModifiers.Control);
        f.Window.KeyReleaseQwerty(PhysicalKey.K, RawInputModifiers.Control); f.Pump();
        Assert.True(panel.IsVisible);
        Assert.False(button.IsVisible);
    }

    [AvaloniaFact]
    public void TopSearchFieldUsesThePillAsItsOnlyFrame()
    {
        using var f = new Fixture(); f.Window.Width = 1280; f.Pump();
        f.Window.FindControl<Button>("TopSearchButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var panel = f.Window.FindControl<Border>("TopSearchPanel")!;
        var box = f.Window.FindControl<TextBox>("TopSearchBox")!;
        Assert.Equal(new Thickness(1), panel.BorderThickness);
        var inner = box.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_BorderElement");
        Assert.Equal(new Thickness(0), inner.BorderThickness);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)inner.Background!).Color);
        var close = panel.GetVisualDescendants().OfType<Button>().Single();
        var glyph = close.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
        Assert.True(glyph.StrokeThickness >= 1.5);
        Assert.True(glyph.Bounds.Width > 0 && glyph.Bounds.Height > 0);
        var panelLeft = panel.TranslatePoint(default, f.Window)!.Value.X;
        var boxLeft = box.TranslatePoint(default, f.Window)!.Value.X;
        var closeLeft = close.TranslatePoint(default, f.Window)!.Value.X;
        Assert.True(boxLeft > panelLeft && closeLeft > boxLeft);
    }

    [AvaloniaFact]
    public async Task TabCardBorderEndsAtTheTabRightEdgeAndPlusFollowsLastTab()
    {
        using var f = new Fixture();
        await f.Window.OpenPathAsync(f.F("luźny.txt"));
        await f.Window.OpenPathAsync(Path.Combine(f.DirA, "a1.txt")); f.Pump();
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var items = list.GetRealizedContainers().OfType<ListBoxItem>().OrderBy(i => i.TranslatePoint(default, f.Window)!.Value.X).ToArray();
        Assert.Equal(2, items.Length);
        var card = items[0].GetVisualDescendants().OfType<Border>().First(b => b.BorderThickness == new Thickness(0, 0, 1, 0) && b.Bounds.Height >= 35);
        Assert.Equal(180, items[0].Bounds.Width, 1);
        Assert.Equal(36, items[0].Bounds.Height, 1);
        Assert.Equal(36, card.Bounds.Height, 1);
        Assert.Equal(items[0].Bounds.Width, card.Bounds.Width, 1);
        Assert.Equal(new Thickness(10, 0, 3, 0), card.Padding);
        var lastRight = items[1].TranslatePoint(new Point(items[1].Bounds.Width, 0), f.Window)!.Value.X;
        var plus = f.Window.FindControl<Button>("AddTabButton")!;
        var plusLeft = plus.TranslatePoint(default, f.Window)!.Value.X;
        Assert.InRange(plusLeft - lastRight, -1, 1);

        for (var i = 0; i < 8; i++) f.VM.OpenDocument(new DocumentBuffer());
        f.Window.Width = 900; f.Pump();
        var activeList = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var listRight = activeList.TranslatePoint(new Point(activeList.Bounds.Width, 0), f.Window)!.Value.X;
        plusLeft = plus.TranslatePoint(default, f.Window)!.Value.X;
        Assert.InRange(plusLeft - listRight, -1, 1);
        Assert.True(plusLeft + plus.Bounds.Width <= f.Window.ClientSize.Width);
        var split = f.Window.FindControl<Button>("SplitVerticalButton")!;
        var splitLeft = split.TranslatePoint(default, f.Window)!.Value.X;
        Assert.True(plusLeft + plus.Bounds.Width <= splitLeft);
    }

    [AvaloniaFact]
    public void SplitButtonsExposeDistinctIconsAndActiveState()
    {
        using var f = new Fixture(); f.Window.Width = 1280; f.Pump();
        var vertical = f.Window.FindControl<Button>("SplitVerticalButton")!;
        var horizontal = f.Window.FindControl<Button>("SplitHorizontalButton")!;
        var v = Assert.IsType<Avalonia.Controls.Shapes.Path>(vertical.Content);
        var h = Assert.IsType<Avalonia.Controls.Shapes.Path>(horizontal.Content);
        Assert.NotEqual(v.Data, h.Data);
        vertical.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Contains("split-active", vertical.Classes);
        Assert.DoesNotContain("split-active", horizontal.Classes);
        horizontal.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Contains("split-active", horizontal.Classes);
        Assert.DoesNotContain("split-active", vertical.Classes);
    }
}
