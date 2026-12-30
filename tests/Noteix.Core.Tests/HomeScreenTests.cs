using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;

namespace Noteix.Core.Tests;

public sealed class HomeScreenTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-home-" + Guid.NewGuid());
        public SettingsStore Store { get; }
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public Fixture(AppSettings? settings = null)
        {
            Directory.CreateDirectory(Root);
            Store = new SettingsStore(Path.Combine(Root, "settings.json"));
            if (settings is not null) Store.Save(settings);
            Window = new MainWindow(Store) { DataContext = VM, Width = 1280, Height = 800 };
            Window.Show(); Pump();
        }
        public void Pump() { Window.UpdateLayout(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public void Dispose()
        {
            foreach (var dialog in Window.OwnedWindows.ToArray()) dialog.Close();
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace);
            Window.Close(); Directory.Delete(Root, true);
        }
    }

    private static void Click(Button button) => button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));


    private static async Task WaitUntil(Func<bool> condition)
    {
        for (var i = 0; i < 200 && !condition(); i++) await Task.Delay(10);
        Assert.True(condition());
    }

    private static void PressCtrl(Window window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.Control);
        window.KeyReleaseQwerty(key, RawInputModifiers.Control);
    }

    [AvaloniaFact]
    public void TopBarSwitchesBetweenHomeAndEditorActions()
    {
        using var f = new Fixture();
        var homeActions = f.Window.FindControl<StackPanel>("HomeActions")!;
        var editorActions = f.Window.FindControl<StackPanel>("EditorActions")!;
        Assert.True(homeActions.IsEffectivelyVisible);
        Assert.False(editorActions.IsEffectivelyVisible);
        Assert.Equal(new[] { "Nowy plik", "Otwórz folder", "Otwórz plik" }, homeActions.Children.OfType<Button>().Select(Avalonia.Automation.AutomationProperties.GetName));
        foreach (var name in new[] { "TopHomeNewButton", "TopHomeOpenFolderButton", "TopHomeOpenFileButton" })
            Assert.True(f.Window.FindControl<Button>(name)!.IsEffectivelyVisible);
        Assert.False(f.Window.FindControl<Button>("TopUndoButton")!.IsEffectivelyVisible);
        var homeFileIcon = Assert.IsType<Avalonia.Controls.Shapes.Path>(f.Window.FindControl<Button>("TopHomeOpenFileButton")!.Content);
        var saveIcon = Assert.IsType<Avalonia.Controls.Shapes.Path>(f.Window.FindControl<Button>("TopSaveButton")!.Content);
        Assert.NotEqual(saveIcon.Data!.Bounds, homeFileIcon.Data!.Bounds);
        f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
        Assert.False(homeActions.IsEffectivelyVisible);
        Assert.True(editorActions.IsEffectivelyVisible);
        Assert.True(f.Window.FindControl<Button>("TopUndoButton")!.IsEffectivelyVisible);
        Assert.True(f.Window.FindControl<Button>("TopSaveAllButton")!.IsEffectivelyVisible);
        Assert.False(f.Window.FindControl<Button>("TopHomeNewButton")!.IsEffectivelyVisible);
        f.VM.SelectedWorkspace!.Buffer = null; f.Pump();
        Assert.True(homeActions.IsEffectivelyVisible);
        Assert.False(editorActions.IsEffectivelyVisible);
    }

    [AvaloniaFact]
    public async Task ClosingLastDocumentOpensHomeAndClosingHomeClosesApplication()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
        Assert.False(f.VM.SelectedWorkspace!.IsHome);
        PressCtrl(f.Window, PhysicalKey.W);
        await WaitUntil(() => f.VM.SelectedWorkspace?.IsHome == true);
        Assert.True(f.Window.IsVisible);
        Assert.True(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);
        f.Window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control);
        await WaitUntil(() => !f.Window.IsVisible);
    }

    [AvaloniaFact]
    public async Task ClosingHomeWithAnotherTabOnlyClosesHomeTab()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
        var document = f.VM.SelectedWorkspace!;
        Click(f.Window.FindControl<Button>("AddTabButton")!); f.Pump();
        var home = f.VM.SelectedWorkspace!;
        Assert.True(home.IsHome);
        Assert.Equal(2, f.VM.Workspaces.Count);
        PressCtrl(f.Window, PhysicalKey.W);
        await WaitUntil(() => !f.VM.Workspaces.Contains(home));
        Assert.True(f.Window.IsVisible);
        Assert.Single(f.VM.Workspaces);
        Assert.Same(document, f.VM.SelectedWorkspace);
        Assert.False(document.IsHome);
    }

    [AvaloniaFact]
    public async Task ProjectAddMenuCreatesSubfolderThroughCompactDialog()
    {
        using var f = new Fixture();
        var folder = Path.Combine(f.Root, "Projekt");
        var sub = Path.Combine(folder, "sub");
        Directory.CreateDirectory(sub);
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        var workspace = f.VM.SelectedWorkspace!;
        var node = workspace.Entries.Single(e => e.IsDirectory && e.Label == "sub");
        workspace.SelectedEntry = node; f.Pump();

        var add = f.Window.GetVisualDescendants().OfType<Button>().Single(b => Avalonia.Automation.AutomationProperties.GetName(b) == "Nowy plik lub folder");
        Assert.False(string.IsNullOrEmpty(ToolTip.GetTip(add) as string));
        Click(add); f.Pump();
        var menu = f.Window.GetVisualDescendants().OfType<ContextMenu>().Single(m => m.Items.OfType<MenuItem>().Any(i => i.Header as string == "Nowy folder…"));
        var headers = menu.Items.OfType<MenuItem>().Select(i => i.Header as string).ToArray();
        Assert.Equal(new[] { "Nowy plik…", "Nowy folder…" }, headers);
        Assert.All(menu.Items.OfType<MenuItem>(), item => Assert.IsType<Avalonia.Controls.Shapes.Path>(item.Icon));
        Assert.False(Directory.Exists(Path.Combine(sub, "nowy")));
        var folderItem = menu.Items.OfType<MenuItem>().Single(i => (string)i.Header! == "Nowy folder…");
        var hoverBorder = folderItem.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "PART_LayoutRoot");
        Assert.Equal(new CornerRadius(7), hoverBorder.CornerRadius);
        var palette = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[f.Window.ActualThemeVariant]!;
        ((Avalonia.Controls.IPseudoClasses)folderItem.Classes).Set(":pointerover", true); f.Pump();
        Assert.Equal(((SolidColorBrush)palette["SoftHover"]!).Color, ((ISolidColorBrush)hoverBorder.Background!).Color);
        ((Avalonia.Controls.IPseudoClasses)folderItem.Classes).Set(":pointerover", false); f.Pump();

        folderItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        await WaitUntil(() => f.Window.OwnedWindows.Count == 1);
        var dialog = Assert.IsType<NoteixDialog>(f.Window.OwnedWindows.Single());
        dialog.UpdateLayout(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); dialog.UpdateLayout();
        Assert.InRange(dialog.Height, 130, 150);
        var nameBox = dialog.GetVisualDescendants().OfType<TextBox>().Single();
        var ok = dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "OK");
        var cancel = dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Anuluj");
        Assert.Contains("primary", ok.Classes);
        Assert.Equal(Avalonia.Layout.HorizontalAlignment.Center, ok.HorizontalContentAlignment);
        Assert.Equal(Avalonia.Layout.VerticalAlignment.Center, ok.VerticalContentAlignment);
        Assert.Equal(Avalonia.Layout.HorizontalAlignment.Center, cancel.HorizontalContentAlignment);
        Assert.Equal(34, ok.Bounds.Height, 1);
        var okRight = ok.TranslatePoint(new Point(ok.Bounds.Width, ok.Bounds.Height), dialog)!.Value;
        Assert.InRange(dialog.ClientSize.Height - okRight.Y, 8, 20);
        Assert.True(okRight.X <= dialog.ClientSize.Width - 10);
        Assert.True(Math.Abs(okRight.X - cancel.TranslatePoint(new Point(cancel.Bounds.Width, cancel.Bounds.Height), dialog)!.Value.X) >= 88);
        nameBox.Text = "nowy";
        Click(ok);
        await WaitUntil(() => Directory.Exists(Path.Combine(sub, "nowy")));
        Assert.True(Directory.Exists(Path.Combine(sub, "nowy")));
    }

    [AvaloniaFact]
    public async Task ClosingLastProjectFileKeepsSidebarAndCloseProjectReturnsHome()
    {
        using var f = new Fixture();
        var folder = Path.Combine(f.Root, "Projekt");
        Directory.CreateDirectory(folder);
        var file = Path.Combine(folder, "a.txt");
        await File.WriteAllTextAsync(file, "x");
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        await f.Window.OpenPathAsync(file); f.Pump();
        var project = f.VM.SelectedWorkspace!;
        Assert.True(project.IsFolder);
        Assert.NotNull(project.Buffer);
        PressCtrl(f.Window, PhysicalKey.W);
        await WaitUntil(() => project.Buffer is null);
        Assert.True(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
        Assert.Same(project, f.VM.SelectedWorkspace);
        Assert.False(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);

        await f.Window.OpenPathAsync(file); f.Pump();
        var menu = f.Window.BuildProjectMenu();
        var close = menu.Items.OfType<MenuItem>().Single(i => i.Header as string == "Zamknij projekt");
        close.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        await WaitUntil(() => f.VM.SelectedWorkspace?.IsHome == true);
        Assert.DoesNotContain(project, f.VM.Workspaces);
        Assert.True(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);
        Assert.False(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
        Assert.DoesNotContain(f.Window.BuildProjectMenu().Items.OfType<MenuItem>(), i => i.Header as string == "Zamknij projekt");
    }

    [AvaloniaFact]
    public async Task ProjectMenuListsMultipleProjectsWithIconsAndSwitchesToNoProject()
    {
        using var f = new Fixture();
        var first = Path.Combine(f.Root, "Pierwszy");
        var second = Path.Combine(f.Root, "Drugi");
        Directory.CreateDirectory(first); Directory.CreateDirectory(second);
        await File.WriteAllTextAsync(Path.Combine(first, "a.txt"), "a");
        await File.WriteAllTextAsync(Path.Combine(second, "b.txt"), "b");
        await f.Window.OpenFolderPathAsync(first); f.Pump();
        await f.Window.OpenFolderPathAsync(second); f.Pump();
        var projects = f.VM.Workspaces.Where(w => w.IsFolder).ToArray();
        Assert.Equal(2, projects.Length);
        var menu = f.Window.BuildProjectMenu();
        Assert.All(menu.Items.OfType<MenuItem>(), item => Assert.IsType<Avalonia.Controls.Shapes.Path>(item.Icon));
        var firstItem = menu.Items.OfType<MenuItem>().Single(i => i.Header as string == "Pierwszy");
        var secondItem = menu.Items.OfType<MenuItem>().Single(i => i.Header as string == "Drugi");
        Assert.Contains("Zamknij projekt", menu.Items.OfType<MenuItem>().Select(i => i.Header as string));
        Assert.Contains("Bez projektu", menu.Items.OfType<MenuItem>().Select(i => i.Header as string));
        Assert.Contains("Otwórz folder…", menu.Items.OfType<MenuItem>().Select(i => i.Header as string));
        firstItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); f.Pump();
        Assert.Same(projects.Single(p => p.FolderTitle == "Pierwszy"), f.VM.SelectedWorkspace);
        secondItem.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); f.Pump();
        Assert.Same(projects.Single(p => p.FolderTitle == "Drugi"), f.VM.SelectedWorkspace);
        menu.Items.OfType<MenuItem>().Single(i => i.Header as string == "Bez projektu").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent)); f.Pump();
        Assert.True(f.VM.SelectedWorkspace!.IsHome);
        Assert.False(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible);
        Assert.True(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);
    }

    [AvaloniaFact]
    public async Task LongProjectNameEllipsizesWithChevronAndEvenHoverMargins()
    {
        using var f = new Fixture();
        var folder = Path.Combine(f.Root, "Agents Standard Developement Workflow");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, "a.txt"), "x");
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        var switcher = f.Window.FindControl<Button>("ProjectSwitcherButton")!;
        Assert.Equal(30, switcher.Bounds.Height, 1);
        Assert.Equal(new Thickness(4, 0), switcher.Padding);
        var pill = switcher.GetVisualDescendants().OfType<Border>().Single(b => b.Classes.Contains("projectNamePill"));
        Assert.Equal(new CornerRadius(0), pill.CornerRadius);
        Assert.Equal(new Thickness(4, 2), pill.Padding);
        Assert.InRange(pill.Bounds.Height, 10, 20);
        var label = switcher.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "PROJEKT");
        var title = switcher.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text!.StartsWith("Agents"));
        Assert.Equal(FontWeight.Normal, title.FontWeight);
        Assert.Equal(FontWeight.SemiBold, label.FontWeight);
        Assert.Equal(TextTrimming.CharacterEllipsis, title.TextTrimming);
        var chevron = switcher.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
        Assert.Equal(0, chevron.Opacity);
        var labelBottom = label.TranslatePoint(new Point(0, label.Bounds.Height), switcher)!.Value.Y;
        var pillLeft = pill.TranslatePoint(default, switcher)!.Value.X;
        var pillTop = pill.TranslatePoint(default, switcher)!.Value.Y;
        var pillRight = pill.TranslatePoint(new Point(pill.Bounds.Width, 0), switcher)!.Value.X;
        Assert.True(pillTop >= labelBottom - 1);
        var titleLeft = title.TranslatePoint(default, switcher)!.Value.X;
        var titleRight = title.TranslatePoint(new Point(title.Bounds.Width, 0), switcher)!.Value.X;
        var chevronLeft = chevron.TranslatePoint(default, switcher)!.Value.X;
        var chevronRight = chevron.TranslatePoint(new Point(chevron.Bounds.Width, 0), switcher)!.Value.X;
        Assert.InRange(titleLeft - pillLeft, 3, 5);
        Assert.InRange(pillRight - chevronRight, 3, 5);
        Assert.InRange(chevronLeft - titleRight, 3, 5);
        Assert.True(titleRight < chevronLeft);
        var presenter = switcher.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");
        Assert.Equal(switcher.Bounds.Width, presenter.Bounds.Width, 1);
        Assert.Equal(30, presenter.Bounds.Height, 1);
        Assert.True(pill.Background is not ISolidColorBrush before || before.Color.A == 0);
        ((Avalonia.Controls.IPseudoClasses)switcher.Classes).Set(":pointerover", true); f.Pump();
        Assert.True(presenter.Background is not ISolidColorBrush outer || outer.Color.A == 0);
        Assert.True(pill.Background is not ISolidColorBrush hovered || hovered.Color.A == 0);
        Assert.Equal(FontWeight.Bold, title.FontWeight);
        Assert.Equal(1, chevron.Opacity);
    }

    [AvaloniaFact]
    public async Task DarkThemeTreeChevronsUseBorderTone()
    {
        using var f = new Fixture(new AppSettings { Theme = AppTheme.Dark });
        var folder = Path.Combine(f.Root, "Projekt");
        Directory.CreateDirectory(Path.Combine(folder, "sub"));
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        Assert.Equal(ThemeVariant.Dark, f.Window.ActualThemeVariant);
        var item = f.Window.FindControl<TreeView>("ProjectTree")!.GetVisualDescendants().OfType<TreeViewItem>().First();
        var toggle = item.GetVisualDescendants().OfType<Avalonia.Controls.Primitives.ToggleButton>().Single(t => t.Name == "PART_ExpandCollapseChevron");
        var path = toggle.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
        var dark = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Dark]!;
        var frame = ((SolidColorBrush)dark["WindowFrame"]!).Color;
        Assert.Equal(frame, ((ISolidColorBrush)path.Fill!).Color);
        Assert.Equal(frame, ((ISolidColorBrush)toggle.Foreground!).Color);
        Assert.NotEqual(Colors.White, ((ISolidColorBrush)path.Fill!).Color);
        var switcher = f.Window.FindControl<Button>("ProjectSwitcherButton")!;
        var sidebar = f.Window.FindControl<Border>("ProjectSidebar")!;
        var sidebarTop = sidebar.TranslatePoint(default, f.Window)!.Value.Y;
        Assert.InRange(switcher.TranslatePoint(default, f.Window)!.Value.Y - sidebarTop, 0, 12);
        var header = Assert.IsType<Grid>(f.Window.FindControl<Grid>("ProjectHeader")!.Parent);
        Assert.Equal(38, header.RowDefinitions[0].Height.Value);
    }

    [AvaloniaFact]
    public async Task SidebarEdgeMeetsTabStripWithoutGap()
    {
        using var f = new Fixture();
        var folder = Path.Combine(f.Root, "Projekt");
        Directory.CreateDirectory(folder);
        await File.WriteAllTextAsync(Path.Combine(folder, "a.txt"), "x");
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        var sidebar = f.Window.FindControl<Border>("ProjectSidebar")!;
        var tabs = f.Window.FindControl<Border>("TabStripBorder")!;
        var sidebarRight = sidebar.TranslatePoint(new Point(sidebar.Bounds.Width, 0), f.Window)!.Value.X;
        var tabsLeft = tabs.TranslatePoint(default, f.Window)!.Value.X;
        Assert.Equal(sidebarRight, tabsLeft, 1);
        var splitter = f.Window.FindControl<GridSplitter>("SidebarSplitter")!;
        Assert.True(splitter.IsVisible);
        Assert.Equal(GridResizeDirection.Columns, splitter.ResizeDirection);
        Assert.Equal(GridResizeBehavior.CurrentAndNext, splitter.ResizeBehavior);
        var splitterLeft = splitter.TranslatePoint(default, f.Window)!.Value.X;
        var splitterRight = splitterLeft + splitter.Bounds.Width;
        Assert.InRange(splitterLeft, sidebarRight - 4, sidebarRight);
        Assert.InRange(splitterRight, sidebarRight, sidebarRight + 4);
        var layout = Assert.IsType<Grid>(sidebar.Parent);
        Assert.Equal(2, layout.ColumnDefinitions.Count);
    }

    [AvaloniaFact]
    public void HomeHasCompactLeftHeaderAndSettingsButtonOpensHomeSection()
    {
        using var f = new Fixture();
        var home = f.Window.FindControl<ScrollViewer>("HomeView")!;
        Assert.DoesNotContain(home.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Prosty, nowoczesny edytor tekstu.");
        var logo = home.GetVisualDescendants().OfType<Image>().Single();
        Assert.Equal(44, logo.Bounds.Width, 1);
        Assert.Equal(44, logo.Bounds.Height, 1);
        var title = home.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Noteix");
        Assert.Equal(24, title.FontSize);
        Assert.True(title.TranslatePoint(default, f.Window)!.Value.X < f.Window.Bounds.Width / 2);
        var settings = f.Window.FindControl<Button>("HomeSettingsButton")!;
        Assert.Contains(settings.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == "Ustawienia strony głównej");
        Assert.Single(settings.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>());
        Click(settings); f.Pump();
        var dialog = Assert.IsType<SettingsWindow>(Assert.Single(f.Window.OwnedWindows));
        var tabs = dialog.GetVisualDescendants().OfType<TabControl>().Single();
        Assert.Equal(3, tabs.SelectedIndex);
        Assert.Equal("Strona główna", Assert.IsType<TabItem>(tabs.Items[3]!).Header);
        dialog.Close(); f.Pump();
    }

    [AvaloniaFact]
    public void HomeSettingsToggleSectionsAndPersist()
    {
        using var f = new Fixture();
        Click(f.Window.FindControl<Button>("HomeSettingsButton")!); f.Pump();
        var dialog = Assert.IsType<SettingsWindow>(Assert.Single(f.Window.OwnedWindows));
        CheckBox Find(string name) => dialog.GetVisualDescendants().OfType<CheckBox>().Single(c => c.Name == name);
        var files = Find("ShowRecentFilesHomeChoice");
        var favorites = Find("ShowFavoritesHomeChoice");
        var newTabBlank = Find("NewTabBlankChoice");
        Assert.True(files.IsChecked);
        Assert.True(favorites.IsChecked);
        Assert.False(newTabBlank.IsChecked);
        files.IsChecked = false; favorites.IsChecked = false; newTabBlank.IsChecked = true; f.Pump();
        var saved = f.Store.Load();
        Assert.False(saved.ShowRecentFilesOnHome);
        Assert.True(saved.ShowRecentFoldersOnHome);
        Assert.False(saved.ShowFavoritesOnHome);
        Assert.True(saved.NewTabOpensBlankDocument);
        Assert.False(f.VM.ShowRecentFilesOnHome);
        Assert.False(f.VM.ShowFavoritesOnHome);
        Assert.False(f.Window.FindControl<StackPanel>("RecentFilesSection")!.IsVisible);
        Assert.True(f.Window.FindControl<StackPanel>("RecentFoldersSection")!.IsVisible);
        Assert.False(f.Window.FindControl<StackPanel>("FavoritesSection")!.IsVisible);
        dialog.Close(); f.Pump();
    }

    [AvaloniaFact]
    public void NewTabOpensHomeByDefaultAndBlankWhenOptionEnabled()
    {
        using (var f = new Fixture())
        {
            f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
            Click(f.Window.FindControl<Button>("AddTabButton")!); f.Pump();
            Assert.True(f.VM.SelectedWorkspace!.IsHome);
            Assert.Null(f.VM.SelectedWorkspace.Buffer);
            Assert.True(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);
            Assert.Equal(2, f.VM.LooseWorkspaces.Count);
        }
        using (var f = new Fixture(new AppSettings { NewTabOpensBlankDocument = true }))
        {
            f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
            Click(f.Window.FindControl<Button>("AddTabButton")!); f.Pump();
            Assert.False(f.VM.SelectedWorkspace!.IsHome);
            Assert.NotNull(f.VM.SelectedWorkspace.Buffer);
            Assert.False(f.Window.FindControl<ScrollViewer>("HomeView")!.IsVisible);
        }
    }

    [AvaloniaFact]
    public async Task FavoritesCanBeAddedFromRecentsAndRemoved()
    {
        using var f = new Fixture();
        var file = Path.Combine(f.Root, "ulubiony.txt");
        File.WriteAllText(file, "x");
        await f.Window.OpenPathAsync(file); f.Pump();
        Click(f.Window.FindControl<Button>("AddTabButton")!); f.Pump();
        Assert.True(f.VM.SelectedWorkspace!.IsHome);
        var recentList = f.Window.FindControl<ItemsControl>("RecentFilesList")!;
        var addStar = recentList.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("homeStar"));
        Click(addStar); f.Pump();
        Assert.Equal(file, Assert.Single(f.Store.Load().FavoriteFiles));
        var favorite = Assert.Single(f.VM.Favorites);
        Assert.Equal(file, favorite.Path);
        Assert.False(favorite.IsFolder);
        Assert.True(f.Window.FindControl<StackPanel>("FavoritesSection")!.IsVisible);
        var favoritesList = f.Window.FindControl<ItemsControl>("FavoritesList")!;
        var removeStar = favoritesList.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("homeStar"));
        Click(removeStar); f.Pump();
        Assert.Empty(f.Store.Load().FavoriteFiles);
        Assert.Empty(f.VM.Favorites);
        Assert.True(f.Window.FindControl<StackPanel>("FavoritesSection")!.IsVisible);
    }

    [AvaloniaFact]
    public async Task FolderFavoriteCanBeAddedAndSidebarIsCompact()
    {
        using var f = new Fixture();
        var folder = Path.Combine(f.Root, "Projekt");
        Directory.CreateDirectory(Path.Combine(folder, "sub"));
        File.WriteAllText(Path.Combine(folder, "a.txt"), "x");
        await f.Window.OpenFolderPathAsync(folder); f.Pump();
        var switcher = f.Window.FindControl<Button>("ProjectSwitcherButton")!;
        var headerPaths = switcher.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().ToArray();
        Assert.Single(headerPaths);
        Assert.Equal(9, headerPaths[0].Width, 1);
        Assert.Equal(12, switcher.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Projekt").FontSize);
        Assert.Equal(30, switcher.Bounds.Height, 1);
        Assert.Equal(new CornerRadius(4), switcher.CornerRadius);
        Assert.Equal(new Thickness(4, 0), switcher.Padding);
        var namePill = switcher.GetVisualDescendants().OfType<Border>().Single(b => b.Classes.Contains("projectNamePill"));
        Assert.Equal(new CornerRadius(0), namePill.CornerRadius);
        Assert.Equal(new Thickness(4, 2), namePill.Padding);
        Assert.Equal(FontWeight.Normal, switcher.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Projekt").FontWeight);
        Assert.InRange(switcher.Bounds.Width, 142, 154);
        var presenter = switcher.GetVisualDescendants().OfType<Avalonia.Controls.Presenters.ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");
        Assert.Equal(switcher.Bounds.Width, presenter.Bounds.Width, 1);
        Assert.Equal(30, presenter.Bounds.Height, 1);
        var refresh = f.Window.GetVisualDescendants().OfType<Button>().Single(b => Avalonia.Automation.AutomationProperties.GetName(b) == "Odśwież projekt");
        var add = f.Window.GetVisualDescendants().OfType<Button>().Single(b => Avalonia.Automation.AutomationProperties.GetName(b) == "Nowy plik lub folder");
        Assert.Equal(switcher.TranslatePoint(new Point(switcher.Bounds.Width, 0), f.Window)!.Value.X, refresh.TranslatePoint(default, f.Window)!.Value.X, 1);
        Assert.Equal(12, refresh.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single().Width, 1);
        Assert.Equal(12, add.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single().Width, 1);
        var item = f.Window.FindControl<TreeView>("ProjectTree")!.GetVisualDescendants().OfType<TreeViewItem>().First();
        Assert.Equal(26, item.MinHeight);
        Assert.Equal(new Thickness(5, 2), item.Padding);
        Assert.Equal(new Thickness(0), item.Margin);
        Assert.Equal(new CornerRadius(0), item.CornerRadius);
        Assert.Equal(11, item.GetVisualDescendants().OfType<TextBlock>().First().FontSize);
        var chevronContainer = item.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_ExpandCollapseChevronContainer");
        Assert.Equal(new Thickness(7, 0, 2, 0), chevronContainer.Margin);
        var toggle = item.GetVisualDescendants().OfType<ToggleButton>().Single(t => t.Name == "PART_ExpandCollapseChevron");
        Assert.Equal(10, toggle.Bounds.Width, 1);
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var frame = ((SolidColorBrush)light["WindowFrame"]!).Color;
        Assert.Equal(frame, ((ISolidColorBrush)toggle.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single().Fill!).Color);
        var sidebarTop = f.Window.FindControl<Border>("ProjectSidebar")!.TranslatePoint(default, f.Window)!.Value.Y;
        Assert.InRange(switcher.TranslatePoint(default, f.Window)!.Value.Y - sidebarTop, 0, 12);

        f.VM.SwitchToLoose(); f.Pump();
        Assert.True(f.VM.SelectedWorkspace!.IsHome);
        var recentFolders = f.Window.FindControl<ItemsControl>("RecentFoldersList")!;
        var star = recentFolders.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("homeStar"));
        Click(star); f.Pump();
        Assert.Equal(folder, Assert.Single(f.Store.Load().FavoriteFolders));
        Assert.True(Assert.Single(f.VM.Favorites).IsFolder);
    }
}
