using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly SettingsStore settingsStore;
    private AppSettings settings;
    private static string Version => Noteix.Desktop.BuildInfo.Display;
    public MainWindow() : this(new SettingsStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Noteix", "settings.json"))) { }
    public MainWindow(SettingsStore settingsStore)
    {
        this.settingsStore = settingsStore;
        InitializeComponent();
        WorkspaceList.AddHandler(PointerPressedEvent, WorkspacePointerPressed, RoutingStrategies.Tunnel);
        InitializeEditorIntegration();
        InitializeProjectSearch();
        InitializeTouchChrome();
        DragDrop.SetAllowDrop(this, true);
        AddHandler(DragDrop.DragOverEvent, OnDragOver);
        AddHandler(DragDrop.DropEvent, OnDrop);
        WorkspaceList.AddHandler(PointerMovedEvent, WorkspacePointerMoved, RoutingStrategies.Tunnel);
        WorkspaceList.AddHandler(PointerReleasedEvent, WorkspacePointerReleased, RoutingStrategies.Tunnel);
        WorkspaceList.AddHandler(PointerWheelChangedEvent, WorkspacePointerWheel, RoutingStrategies.Tunnel);
        PropertyChanged += (_, change) => { if (change.Property == OffScreenMarginProperty) WindowLayout.Margin = OffScreenMargin; };
        WindowLayout.Margin = OffScreenMargin;
        LayoutUpdated += (_, _) => UpdateTabFlares();
        InitializeSplitIntegration();
        SizeChanged += (_, _) => Classes.Set("compact", Bounds.Width < 1120);
        Classes.Set("compact", Width < 1120);
        settings = settingsStore.Load();
        _ = new TransientScrollbars(this);
        InitializeLifetime();
        DataContextChanged += (_, _) => LoadRecentPaths();
        Opened += (_, _) => LoadRecentPaths();
        foreach (var pane in new[] { DocumentView, RightDocumentView })
        {
            pane.ConfigurePreferences(settings.FontFamily, settings.FontSize, settings.WordWrap, settings.LineNumbers);
            pane.SetMinimap(settings.Minimap);
            pane.SetIndentGuides(settings.ShowIndentGuides);
            pane.SetWhitespace(settings.ShowWhitespace);
            pane.HorizontalScrollSpeed = settings.HorizontalScrollSpeed;
            pane.PreferencesChanged += () =>
            {
                settings = settings with { FontFamily = pane.Editor.FontFamily.Name, FontSize = pane.BaseFontSize, WordWrap = pane.Editor.WordWrap, LineNumbers = pane.LineNumbersOverride, Minimap = pane.MinimapEnabled };
                var other = pane == DocumentView ? RightDocumentView : DocumentView;
                other.ConfigurePreferences(settings.FontFamily, settings.FontSize, settings.WordWrap, settings.LineNumbers); other.SetMinimap(settings.Minimap);
                try { settingsStore.Save(settings); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status.Text = "Nie udało się zapisać ustawień edytora: " + ex.Message; }
            };
        }
        ApplyTheme();
        Status.Text = $"Noteix {Version}";
        Opened += (_, _) => FitToScreen();
        Opened += (_, _) => ApplyTheme();
        AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
    }
    private void NavigateTabs(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F7 && splitWorkspace?.ComparisonEnabled == true) { MoveDifference(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1); e.Handled = true; return; }
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
            if (e.Key == Key.S && e.KeyModifiers.HasFlag(KeyModifiers.Alt)) { SaveAllDocuments(sender, e); e.Handled = true; return; }
            if (e.Key == Key.F && shift) { OpenProjectSearch(sender, e); e.Handled = true; return; }
            switch (e.Key)
            {
                case Key.N: NewDocument(sender, e); e.Handled = true; return;
                case Key.O: if (shift) OpenFolder(sender, e); else OpenDocument(sender, e); e.Handled = true; return;
                case Key.W: if (ViewModel.SelectedWorkspace is { } workspace) _ = FileAction(() => CloseWorkspaceAsync(workspace)); e.Handled = true; return;
                case Key.S: _ = FileAction(async () => { if (ViewModel.SelectedWorkspace?.Buffer is { } buffer) await SaveAsync(buffer, shift); }); e.Handled = true; return;
            }
            if (ViewModel.SelectedWorkspace?.Buffer is not null)
            {
                if (e.Key is Key.F or Key.H) { ActiveView.OpenSearch(e.Key == Key.H); e.Handled = true; return; }
                if (e.Key == Key.G) { _ = GoToLineAsync(); e.Handled = true; return; }
                if (e.Key is Key.OemPlus or Key.Add or Key.OemMinus or Key.Subtract) { ActiveView.ChangeZoom(e.Key is Key.OemPlus or Key.Add ? 10 : -10); e.Handled = true; return; }
            }
        }
        if (e.KeyModifiers.HasFlag(KeyModifiers.Alt) && e.Key is Key.Left or Key.Right)
        {
            if (!ioBusy) ViewModel.SelectedWorkspace?.NavigateHistory(e.Key == Key.Left ? -1 : 1); e.Handled = true; return;
        }
        if (e.Key != Key.Tab || !e.KeyModifiers.HasFlag(KeyModifiers.Control) || DataContext is not MainWindowViewModel vm) return;
        var direction = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1;
        var index = vm.SelectedWorkspace is null ? 0 : vm.Workspaces.IndexOf(vm.SelectedWorkspace);
        vm.SelectedWorkspace = vm.Workspaces[(index + direction + vm.Workspaces.Count) % vm.Workspaces.Count];
        e.Handled = true;
    }
    private void FitToScreen()
    {
        var screen = Screens.ScreenFromWindow(this);
        if (screen is null) return;
        Width = Math.Min(Width, screen.WorkingArea.Width / screen.Scaling);
        Height = Math.Min(Height, screen.WorkingArea.Height / screen.Scaling);
    }
    private void ApplyTheme()
    {
        Classes.Set("icons-only", settings.ToolbarIconsOnly);
        ThemeCatalog.Apply(this, settings.Palette);
        foreach (var dialog in OwnedWindows) ThemeCatalog.Apply(dialog, settings.Palette);
        if (Application.Current is { } app) app.RequestedThemeVariant = settings.Theme switch { AppTheme.Light => ThemeVariant.Light, AppTheme.Dark => ThemeVariant.Dark, _ => ThemeVariant.Default };
        DocumentView.ConfigurePalette(settings.Palette); RightDocumentView.ConfigurePalette(settings.Palette);
    }
    private void Minimize(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Maximize(object? sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }
    private void CloseWindow(object? sender, RoutedEventArgs e) => Close();
    private void ShowPlannedFeature(object? sender, RoutedEventArgs e)
    {
        Status.Text = $"Ta funkcja będzie dostępna w etapie {(sender as Button)?.Tag}.";
    }
    private async void CloseTab(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: HomeWorkspaceViewModel workspace }) return;
        if (ViewModel.Workspaces.Count == 1)
        {
            if (ioBusy) Dispatcher.UIThread.Post(Close);
            else Close();
            return;
        }
        await FileAction(() => CloseWorkspaceAsync(workspace));
    }
    // 4 DIP concavity: the same radius as the tab's top corners, so both ends of the tab read alike.
    private static readonly Avalonia.Media.Geometry LeftFlareGeometry = Avalonia.Media.Geometry.Parse("M4,0 A4,4 0 0 1 0,4 L4,4 L5,4 L5,0 Z");
    private static readonly Avalonia.Media.Geometry RightFlareGeometry = Avalonia.Media.Geometry.Parse("M1,0 A4,4 0 0 0 5,4 L1,4 L0,4 L0,0 Z");
    private static readonly Avalonia.Media.Geometry LeftFlareEdgeGeometry = Avalonia.Media.Geometry.Parse("M4,0 A4,4 0 0 1 0,4");
    private static readonly Avalonia.Media.Geometry RightFlareEdgeGeometry = Avalonia.Media.Geometry.Parse("M1,0 A4,4 0 0 0 5,4");
    private void UpdateTabFlares()
    {
        var item = WorkspaceList?.GetRealizedContainers()?.OfType<ListBoxItem>().FirstOrDefault(i => i.IsSelected && i.IsEffectivelyVisible);
        if (item is null)
        {
            if (LeftTabFlare.IsVisible || RightTabFlare.IsVisible || LeftTabFlareEdge.IsVisible || RightTabFlareEdge.IsVisible)
                LeftTabFlare.IsVisible = RightTabFlare.IsVisible = LeftTabFlareEdge.IsVisible = RightTabFlareEdge.IsVisible = false;
            return;
        }
        var topLeft = item.TranslatePoint(default, TitleBarPanel) ?? default;
        var bottom = topLeft.Y + item.Bounds.Height;
        var leftMargin = new Thickness(topLeft.X - 4, bottom - 4, 0, 0);
        var rightMargin = new Thickness(topLeft.X + item.Bounds.Width - 1, bottom - 4, 0, 0);
        if (!ReferenceEquals(LeftTabFlare.Data, LeftFlareGeometry)) LeftTabFlare.Data = LeftFlareGeometry;
        if (!ReferenceEquals(RightTabFlare.Data, RightFlareGeometry)) RightTabFlare.Data = RightFlareGeometry;
        if (LeftTabFlare.Margin != leftMargin) LeftTabFlare.Margin = leftMargin;
        if (RightTabFlare.Margin != rightMargin) RightTabFlare.Margin = rightMargin;
        if (!ReferenceEquals(LeftTabFlareEdge.Data, LeftFlareEdgeGeometry)) LeftTabFlareEdge.Data = LeftFlareEdgeGeometry;
        if (!ReferenceEquals(RightTabFlareEdge.Data, RightFlareEdgeGeometry)) RightTabFlareEdge.Data = RightFlareEdgeGeometry;
        if (LeftTabFlareEdge.Margin != leftMargin) LeftTabFlareEdge.Margin = leftMargin;
        if (RightTabFlareEdge.Margin != rightMargin) RightTabFlareEdge.Margin = rightMargin;
        if (!LeftTabFlare.IsVisible || !RightTabFlare.IsVisible) LeftTabFlare.IsVisible = RightTabFlare.IsVisible = true;
        if (!LeftTabFlareEdge.IsVisible || !RightTabFlareEdge.IsVisible) LeftTabFlareEdge.IsVisible = RightTabFlareEdge.IsVisible = true;
        if (!ReferenceEquals(item.DataContext, lastActiveTab)) { lastActiveTab = item.DataContext as HomeWorkspaceViewModel; EnsureActiveTabVisible(); }
    }

    private HomeWorkspaceViewModel? lastActiveTab;
    private void WorkspacePointerWheel(object? sender, PointerWheelEventArgs e)
    {
        if (WorkspaceList.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault() is not { } scroll) return;
        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        if (max <= 0) return;
        var delta = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? -e.Delta.X : e.Delta.Y;
        scroll.Offset = scroll.Offset.WithX(Math.Clamp(scroll.Offset.X - delta * 48, 0, max));
        e.Handled = true;
    }
    private void EnsureActiveTabVisible()
    {
        if (WorkspaceList?.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault() is not { } scroll) return;
        if (scroll.Viewport.Width <= 0 || scroll.Extent.Width <= scroll.Viewport.Width) return;
        var item = WorkspaceList.GetRealizedContainers().OfType<ListBoxItem>().FirstOrDefault(i => i.IsSelected && i.IsEffectivelyVisible);
        if (item is null) return;
        var left = item.TranslatePoint(default, scroll)?.X ?? 0;
        var right = left + item.Bounds.Width;
        var offset = scroll.Offset.X;
        if (left < 0) offset += left; else if (right > scroll.Viewport.Width) offset += right - scroll.Viewport.Width;
        scroll.Offset = scroll.Offset.WithX(Math.Clamp(offset, 0, Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width)));
    }
    private HomeWorkspaceViewModel? tabDragWorkspace;
    private Point tabDragStart;
    private bool tabDragging;
    private void WorkspacePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Source is not Control source) return;
        var item = source is ListBoxItem listItem ? listItem : source.GetVisualAncestors().OfType<ListBoxItem>().FirstOrDefault();
        if (item?.DataContext is not HomeWorkspaceViewModel workspace) return;
        var point = e.GetCurrentPoint(WorkspaceList);
        if (point.Properties.IsMiddleButtonPressed) { e.Handled = true; _ = FileAction(() => CloseWorkspaceAsync(workspace)); }
        else if (point.Properties.IsLeftButtonPressed) { tabDragWorkspace = workspace; tabDragStart = e.GetPosition(WorkspaceList); tabDragging = false; }
    }
    private void WorkspacePointerMoved(object? sender, PointerEventArgs e)
    {
        if (tabDragWorkspace is null || !e.GetCurrentPoint(WorkspaceList).Properties.IsLeftButtonPressed) { tabDragWorkspace = null; return; }
        var point = e.GetPosition(WorkspaceList);
        if (!tabDragging && Math.Abs(point.X - tabDragStart.X) + Math.Abs(point.Y - tabDragStart.Y) < 8) return;
        tabDragging = true;
        var target = WorkspaceAt(point);
        if (target is null || ReferenceEquals(target, tabDragWorkspace)) return;
        var from = ViewModel.Workspaces.IndexOf(tabDragWorkspace); var to = ViewModel.Workspaces.IndexOf(target);
        if (from < 0 || to < 0 || from == to) return;
        ViewModel.Workspaces.Move(from, to);
        e.Handled = true;
    }
    private HomeWorkspaceViewModel? WorkspaceAt(Point point)
    {
        foreach (var item in WorkspaceList.GetRealizedContainers().OfType<ListBoxItem>())
        {
            var origin = item.TranslatePoint(default, WorkspaceList);
            if (origin is { } offset && new Rect(offset, item.Bounds.Size).Contains(point) && item.DataContext is HomeWorkspaceViewModel workspace) return workspace;
        }
        return null;
    }
    private void WorkspacePointerReleased(object? sender, PointerReleasedEventArgs e) { tabDragWorkspace = null; tabDragging = false; }
    private void TitlePressed(object? sender, PointerPressedEventArgs e)
    {
        var properties = e.GetCurrentPoint(this).Properties;
        var mouse = e.Pointer.Type == PointerType.Mouse;
        if (mouse && !properties.IsLeftButtonPressed) return;
        if (e.Pointer.Type == PointerType.Pen && (properties.IsBarrelButtonPressed || properties.IsEraser)) return;
        if (e.ClickCount == 2) { Maximize(sender, e); e.Handled = true; return; }
        if (mouse) BeginMoveDrag(e);
        else BeginManualWindowDrag(e, WindowDragMode.Move, default);
        e.Handled = true;
    }
    private async void ShowAbout(object? sender, RoutedEventArgs e)
    {
        var dialog = CreateDialog("O aplikacji", 400, 350);
        var close = new Button { Content = "Zamknij", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        close.Click += (_, _) => dialog.Close();
        var repository = new Button { Content = "Repozytorium na GitHub", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        repository.Click += async (_, _) => await dialog.Launcher.LaunchUriAsync(new Uri("https://github.com/bartku-eu/Noteix"));
        SetDialogBody(dialog, new StackPanel
        {
            Margin = new Thickness(24),
            Spacing = 15,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            Children = {
   new Image { Source = new Avalonia.Media.Imaging.Bitmap(Avalonia.Platform.AssetLoader.Open(new Uri("avares://Noteix.Desktop/Assets/Noteix.png"))), Width = 70, Height = 70 },
   new TextBlock { Text = "Noteix", FontSize = 28, FontWeight = Avalonia.Media.FontWeight.Bold, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center },
   new TextBlock { Text = $"Wersja {Version}", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center },
   new TextBlock { Text = "Prosty, nowoczesny edytor tekstu." },
   repository, close }
        });
        await dialog.ShowDialog(this);
    }
    private Window CreateDialog(string title, double width, double height)
    {
        var screen = Screens.ScreenFromWindow(this);
        Window dialog = title == "Ustawienia" ? new SettingsWindow() : new NoteixDialog();
        // The requested size describes the body; our own title bar is added on top of it.
        if (dialog is NoteixDialog chrome) { chrome.SetTitle(title); height += NoteixDialog.ChromeHeight; }
        else dialog.Title = title;
        dialog.Width = Math.Min(width, screen is null ? width : screen.WorkingArea.Width / screen.Scaling - 32);
        dialog.Height = Math.Min(height, screen is null ? height : screen.WorkingArea.Height / screen.Scaling - 32);
        dialog.CanResize = false; dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner; dialog.ShowInTaskbar = false;
        _ = new TransientScrollbars(dialog);
        ThemeCatalog.Apply(dialog, settings.Palette);
        dialog.Styles.Add(new Avalonia.Styling.Style(selector => selector.OfType<Window>())
        {
            Setters = { new Avalonia.Styling.Setter(BackgroundProperty, new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("HomeSurface")),
                new Avalonia.Styling.Setter(ForegroundProperty, new Avalonia.Markup.Xaml.MarkupExtensions.DynamicResourceExtension("Ink")) }
        });
        dialog.Styles.Add(new Avalonia.Styling.Style(selector => selector.OfType<Button>())
        { Setters = { new Avalonia.Styling.Setter(Button.CornerRadiusProperty, new CornerRadius(7)), new Avalonia.Styling.Setter(Button.MinHeightProperty, 34d) } });
        return dialog;
    }
    /// <summary>Places the content inside the dialog body, below the custom title bar.</summary>
    private static void SetDialogBody(Window dialog, Control content)
    {
        if (dialog is NoteixDialog chrome) chrome.Body.Content = content;
        else if (dialog is SettingsWindow settings) settings.Body.Content = content;
        else dialog.Content = content;
    }
}
