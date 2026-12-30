using System.Globalization;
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
        FolderTabsList.AddHandler(PointerWheelChangedEvent, WorkspacePointerWheel, RoutingStrategies.Tunnel);
        foreach (var list in new[] { WorkspaceList, FolderTabsList })
        {
            list.AddHandler(PointerPressedEvent, TabPanPointerPressed, RoutingStrategies.Tunnel);
            list.AddHandler(PointerMovedEvent, TabPanPointerMoved, RoutingStrategies.Tunnel);
            list.AddHandler(PointerReleasedEvent, TabPanPointerReleased, RoutingStrategies.Tunnel);
            list.AddHandler(PointerCaptureLostEvent, (_, _) => EndTabPan(), RoutingStrategies.Tunnel);
            list.SizeChanged += (_, _) => { UpdateTabScrollControls(); ScheduleEnsureActiveTabVisible(); };
        }
        TabStripBorder.SizeChanged += (_, _) => { UpdateTabScrollControls(); ScheduleEnsureActiveTabVisible(); };
        PropertyChanged += (_, change) => { if (change.Property == OffScreenMarginProperty) WindowLayout.Margin = OffScreenMargin; };
        WindowLayout.Margin = OffScreenMargin;
        LayoutUpdated += (_, _) => { UpdateTabFlares(); UpdateTabScrollControls(); StyleProjectTreeChevrons(); NormalizeTitleBarGlyphs(); };
        InitializeSplitIntegration();
        SizeChanged += (_, _) => { Classes.Set("compact", Bounds.Width < 1120); UpdateTabScrollControls(); ScheduleEnsureActiveTabVisible(); };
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
                UpdateMinimapButton(settings.Minimap);
                try { settingsStore.Save(settings); }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status.Text = "Nie udało się zapisać ustawień edytora: " + ex.Message; }
            };
        }
        UpdateMinimapButton(settings.Minimap);
        ApplyTheme();
        Status.Text = $"Noteix {Version}";
        Opened += (_, _) => FitToScreen();
        Opened += (_, _) => ApplyTheme();
        AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
    }
    private void UpdateMinimapButton(bool enabled)
    {
        if (MinimapButton is null) return;
        MinimapButton.Classes.Set("active", enabled);
        var tip = enabled ? "Ukryj minimapę" : "Pokaż minimapę";
        ToolTip.SetTip(MinimapButton, tip);
        Avalonia.Automation.AutomationProperties.SetName(MinimapButton, tip);
    }
    private void ToggleMinimapFromStatus(object? sender, RoutedEventArgs e) => ActiveView.ToggleMinimap();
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
                case Key.K: ShowTopSearch(); e.Handled = true; return;
                case Key.T: AddTab(sender, e); e.Handled = true; return;
                case Key.N: NewDocument(sender, e); e.Handled = true; return;
                case Key.O: if (shift) OpenFolder(sender, e); else OpenDocument(sender, e); e.Handled = true; return;
                case Key.W: if (ViewModel.SelectedWorkspace is { } workspace) _ = FileAction(() => workspace.IsFolder && workspace.Buffer is { } buffer ? CloseFolderBufferAsync(workspace, buffer) : CloseWorkspaceAsync(workspace)); e.Handled = true; return;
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
        if (vm.SelectedWorkspace is { IsFolder: true } folder)
        {
            if (folder.OpenTabs.Count > 1)
            {
                var tabIndex = folder.OpenTabs.IndexOf(folder.Buffer!);
                folder.ActiveTab = folder.OpenTabs[(tabIndex + direction + folder.OpenTabs.Count) % folder.OpenTabs.Count];
            }
        }
        else if (vm.LooseWorkspaces.Count > 1)
        {
            var index = vm.SelectedWorkspace is null ? 0 : vm.LooseWorkspaces.IndexOf(vm.SelectedWorkspace);
            vm.SelectedWorkspace = vm.LooseWorkspaces[(Math.Max(0, index) + direction + vm.LooseWorkspaces.Count) % vm.LooseWorkspaces.Count];
        }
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
        if (workspace.IsHome && ViewModel.Workspaces.Count == 1)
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
    private void NormalizeTitleBarGlyphs()
    {
        if (TitleBarPanel is null) return;
        foreach (var path in TitleBarPanel.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>())
        {
            if (path.Data is null || path.Bounds.Width <= 0 || path.Bounds.Height <= 0) continue;
            var bounds = path.Data.Bounds;
            var width = path.Bounds.Width; var height = path.Bounds.Height;
            double dx, dy;
            if (path.Stretch == Stretch.Uniform)
            {
                var scale = Math.Min(width / Math.Max(0.001, bounds.Width), height / Math.Max(0.001, bounds.Height));
                dx = (width - bounds.Width * scale) / 2;
                dy = (height - bounds.Height * scale) / 2;
            }
            else if (path.Stretch == Stretch.None)
            {
                dx = width / 2 - (bounds.X + bounds.Width / 2);
                dy = height / 2 - (bounds.Y + bounds.Height / 2);
            }
            else continue;
            if (path.RenderTransform is TranslateTransform current && Math.Abs(current.X - dx) < 0.01 && Math.Abs(current.Y - dy) < 0.01) continue;
            path.RenderTransform = new TranslateTransform(dx, dy);
        }
    }

    private const double TabWidthDips = 180;
    private const double TabScrollStep = 180;
    private const double TabScrollControlsWidth = 70;

    private ListBox ActiveTabList => FolderTabsList?.IsVisible == true ? FolderTabsList : WorkspaceList;

    private static ScrollViewer? FindTabScrollViewer(ListBox? list) =>
        list?.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault();

    private void UpdateTabFlares()
    {
        var list = ActiveTabList;
        var item = list?.GetRealizedContainers().OfType<ListBoxItem>().FirstOrDefault(i => i.IsSelected && i.IsEffectivelyVisible);
        if (item is not null && (!ReferenceEquals(item.DataContext, lastActiveTab) || !ReferenceEquals(list, lastActiveTabList)))
        {
            lastActiveTab = item.DataContext;
            lastActiveTabList = list;
            ScheduleEnsureActiveTabVisible();
        }
    }

    private object? lastActiveTab;
    private ListBox? lastActiveTabList;
    private bool ensureTabVisibleQueued;

    private void UpdateTabScrollControls()
    {
        if (TabScrollControls is null || TabHeaderHost is null || TabStripBorder is null || AddTabButton is null || ScrollTabsLeftButton is null || ScrollTabsRightButton is null) return;
        var list = ActiveTabList;
        var scroll = FindTabScrollViewer(list);
        if (scroll is null || list is null || !list.IsVisible)
        {
            if (TabScrollControls.IsVisible) TabScrollControls.IsVisible = false;
            return;
        }
        var arrowsVisible = TabScrollControls.IsVisible;
        var addExtent = AddTabButton.Bounds.Width + AddTabButton.Margin.Left + AddTabButton.Margin.Right;
        if (addExtent <= 0) addExtent = 38;
        var availableWithoutArrows = TabHeaderHost.Bounds.Width + (arrowsVisible ? TabScrollControlsWidth : 0) - addExtent;
        var overflow = availableWithoutArrows > 0 && scroll.Extent.Width > availableWithoutArrows + 0.5;
        if (TabScrollControls.IsVisible != overflow)
        {
            TabScrollControls.IsVisible = overflow;
            if (overflow) Dispatcher.UIThread.Post(UpdateTabScrollControls, DispatcherPriority.Loaded);
        }
        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        var leftEnabled = overflow && scroll.Offset.X > 0.5;
        var rightEnabled = overflow && scroll.Offset.X < max - 0.5;
        if (ScrollTabsLeftButton.IsEnabled != leftEnabled) ScrollTabsLeftButton.IsEnabled = leftEnabled;
        if (ScrollTabsRightButton.IsEnabled != rightEnabled) ScrollTabsRightButton.IsEnabled = rightEnabled;
    }

    private void ScrollTabsLeft(object? sender, RoutedEventArgs e) => ScrollTabsBy(-TabScrollStep);
    private void ScrollTabsRight(object? sender, RoutedEventArgs e) => ScrollTabsBy(TabScrollStep);

    private void ScrollTabsBy(double delta)
    {
        var scroll = FindTabScrollViewer(ActiveTabList);
        if (scroll is null) return;
        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        var target = Math.Clamp(scroll.Offset.X + delta, 0, max);
        if (Math.Abs(target - scroll.Offset.X) > 0.01) scroll.Offset = scroll.Offset.WithX(target);
        UpdateTabScrollControls();
    }

    private void ScheduleEnsureActiveTabVisible()
    {
        if (ensureTabVisibleQueued) return;
        ensureTabVisibleQueued = true;
        Dispatcher.UIThread.Post(() =>
        {
            ensureTabVisibleQueued = false;
            EnsureActiveTabVisible();
            UpdateTabScrollControls();
        }, DispatcherPriority.Loaded);
    }

    private void WorkspacePointerWheel(object? sender, PointerWheelEventArgs e)
    {
        var scroll = FindTabScrollViewer(ActiveTabList);
        if (scroll is null) return;
        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        if (max <= 0) return;
        var delta = Math.Abs(e.Delta.X) > Math.Abs(e.Delta.Y) ? -e.Delta.X : e.Delta.Y;
        if (Math.Abs(delta) < 0.001) return;
        var target = Math.Clamp(scroll.Offset.X - delta * 48, 0, max);
        if (Math.Abs(target - scroll.Offset.X) > 0.01) scroll.Offset = scroll.Offset.WithX(target);
        UpdateTabScrollControls();
        e.Handled = true;
    }

    private void EnsureActiveTabVisible()
    {
        var list = ActiveTabList;
        if (FindTabScrollViewer(list) is not { } scroll) return;
        if (scroll.Viewport.Width <= 0 || scroll.Extent.Width <= scroll.Viewport.Width) return;
        var item = list?.GetRealizedContainers().OfType<ListBoxItem>().FirstOrDefault(i => i.IsSelected && i.IsEffectivelyVisible);
        if (item is null) return;
        var left = item.TranslatePoint(default, scroll)?.X ?? 0;
        var right = left + item.Bounds.Width;
        var offset = scroll.Offset.X;
        if (left < 0) offset += left; else if (right > scroll.Viewport.Width) offset += right - scroll.Viewport.Width;
        var target = Math.Clamp(offset, 0, Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width));
        if (Math.Abs(target - scroll.Offset.X) > 0.01) scroll.Offset = scroll.Offset.WithX(target);
        UpdateTabScrollControls();
    }

    private int tabPanPointerId = -1;
    private ListBox? tabPanList;
    private double tabPanStartX, tabPanStartOffset;
    private bool tabPanning;

    private void TabPanPointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.Type is not (PointerType.Touch or PointerType.Pen)) return;
        if (sender is not ListBox list) return;
        var scroll = FindTabScrollViewer(list);
        if (scroll is null || scroll.Extent.Width <= scroll.Viewport.Width) return;
        tabPanPointerId = e.Pointer.Id;
        tabPanList = list;
        tabPanStartX = e.GetPosition(list).X;
        tabPanStartOffset = scroll.Offset.X;
        tabPanning = false;
    }

    private void TabPanPointerMoved(object? sender, PointerEventArgs e)
    {
        if (tabPanPointerId != e.Pointer.Id || tabPanList is not { } list || !ReferenceEquals(sender, list)) return;
        var dx = e.GetPosition(list).X - tabPanStartX;
        if (!tabPanning)
        {
            if (Math.Abs(dx) < 6) return;
            tabPanning = true;
            e.Pointer.Capture(list);
        }
        var scroll = FindTabScrollViewer(list);
        if (scroll is null) return;
        var max = Math.Max(0, scroll.Extent.Width - scroll.Viewport.Width);
        var target = Math.Clamp(tabPanStartOffset - dx, 0, max);
        if (Math.Abs(target - scroll.Offset.X) > 0.01) scroll.Offset = scroll.Offset.WithX(target);
        UpdateTabScrollControls();
        e.Handled = true;
    }

    private void TabPanPointerReleased(object? sender, PointerReleasedEventArgs e)
    {
        if (tabPanPointerId != e.Pointer.Id) return;
        if (tabPanning)
        {
            e.Pointer.Capture(null);
            e.Handled = true;
        }
        EndTabPan();
    }

    private void EndTabPan()
    {
        tabPanPointerId = -1;
        tabPanList = null;
        tabPanning = false;
    }

    private HomeWorkspaceViewModel? tabDragWorkspace;
    private Point tabDragStart;
    private bool tabDragging;
    private void WorkspacePointerPressed(object? sender, PointerPressedEventArgs e)
    {
        if (e.Pointer.Type != PointerType.Mouse) return;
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
        var strings = AboutLocalization.For(CultureInfo.CurrentUICulture);
        var dialog = CreateDialog(strings.DialogTitle, 760, 416);
        dialog.CanResize = true;
        dialog.MinWidth = 360;
        dialog.MinHeight = 360;
        var panel = new AboutPanel();
        var scroller = new ScrollViewer
        {
            Content = panel,
            HorizontalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = Avalonia.Controls.Primitives.ScrollBarVisibility.Auto,
            Margin = new Thickness(22, 18, 22, 18)
        };
        SetDialogBody(dialog, scroller);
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
