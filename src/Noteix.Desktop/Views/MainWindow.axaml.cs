using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow : Window
{
    private readonly SettingsStore settingsStore;
    private AppSettings settings;
    private static string Version => typeof(MainWindow).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
    public MainWindow() : this(new SettingsStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Noteix", "settings.json"))) { }
    public MainWindow(SettingsStore settingsStore)
    {
        this.settingsStore = settingsStore;
        InitializeComponent();
        InitializeEditorIntegration();
        PropertyChanged += (_, change) => { if (change.Property == OffScreenMarginProperty) WindowLayout.Margin = OffScreenMargin; };
        WindowLayout.Margin = OffScreenMargin;
        InitializeSplitIntegration();
        SizeChanged += (_, _) => Classes.Set("compact", Bounds.Width < 1120);
        Classes.Set("compact", Width < 1120);
        settings = settingsStore.Load();
        DataContextChanged += (_, _) => LoadRecentPaths();
        Opened += (_, _) => LoadRecentPaths();
        foreach (var pane in new[] { DocumentView, RightDocumentView })
        {
            pane.ConfigurePreferences(settings.FontFamily, settings.FontSize, settings.WordWrap, settings.LineNumbers);
            pane.SetMinimap(settings.Minimap);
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
        AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
    }
    private void NavigateTabs(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.F7 && splitWorkspace?.ComparisonEnabled == true) { MoveDifference(e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1); e.Handled = true; return; }
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control))
        {
            var shift = e.KeyModifiers.HasFlag(KeyModifiers.Shift);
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
        if (sender is Button { Tag: HomeWorkspaceViewModel workspace }) await FileAction(() => CloseWorkspaceAsync(workspace));
    }
    private void TitlePressed(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.ClickCount == 2) Maximize(sender, e);
        else BeginMoveDrag(e);
        e.Handled = true;
    }
    private async void ShowSettings(object? sender, RoutedEventArgs e)
    {
        var dialog = CreateDialog("Ustawienia", 460, 510);
        dialog.CanResize = true; dialog.MinWidth = 340; dialog.MinHeight = 280;
        var theme = new ComboBox { Name = "ThemeChoice", ItemsSource = new[] { "Systemowy", "Jasny", "Ciemny" }, SelectedIndex = (int)settings.Theme, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
        var palette = new ComboBox { Name = "PaletteChoice", ItemsSource = ThemeCatalog.Names, SelectedIndex = (int)settings.Palette, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
        var horizontalSpeed = new NumericUpDown { Name = "HorizontalSpeed", Minimum = 1, Maximum = 8, Increment = 0.5m, Value = (decimal)settings.HorizontalScrollSpeed, FormatString = "0.0×" };
        var error = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap, Foreground = Avalonia.Media.Brushes.IndianRed };
        theme.SelectionChanged += (_, _) =>
        {
            if (theme.SelectedIndex < 0) return;
            settings = settings with { Theme = (AppTheme)theme.SelectedIndex };
            ApplyTheme();
            try { settingsStore.Save(settings); error.Text = ""; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error.Text = "Nie udało się zapisać ustawień. " + ex.Message; }
        };
        palette.SelectionChanged += (_, _) =>
        {
            if (palette.SelectedIndex < 0) return;
            settings = settings with { Palette = (AppPalette)palette.SelectedIndex }; ApplyTheme(); SaveAppearance();
        };
        horizontalSpeed.ValueChanged += (_, _) =>
        {
            settings = settings with { HorizontalScrollSpeed = (double)(horizontalSpeed.Value ?? 3) };
            DocumentView.HorizontalScrollSpeed = RightDocumentView.HorizontalScrollSpeed = settings.HorizontalScrollSpeed; SaveAppearance();
        };
        void SaveAppearance()
        {
            try { settingsStore.Save(settings); error.Text = ""; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error.Text = "Nie udało się zapisać ustawień. " + ex.Message; }
        }
        var close = new Button { Content = "Zamknij", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right };
        close.Click += (_, _) => dialog.Close();
        dialog.Content = new StackPanel { Margin = new Thickness(24), Spacing = 16, Children = { new TextBlock { Text = "Wygląd", FontSize = 22, FontWeight = Avalonia.Media.FontWeight.SemiBold }, new TextBlock { Text = "Motyw aplikacji" }, theme, new TextBlock { Text = "Paleta kolorystyczna" }, palette, new TextBlock { Text = "Szybkość bocznej rolki (poziomo)" }, horizontalSpeed, error, close } };
        var settingsContent = dialog.Content; dialog.Content = null;
        dialog.Content = new ScrollViewer { Content = settingsContent };
        await dialog.ShowDialog(this);
    }
    private async void ShowAbout(object? sender, RoutedEventArgs e)
    {
        var dialog = CreateDialog("O aplikacji", 400, 350);
        var close = new Button { Content = "Zamknij", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        close.Click += (_, _) => dialog.Close();
        var repository = new Button { Content = "Repozytorium na GitHub", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
        repository.Click += async (_, _) => await dialog.Launcher.LaunchUriAsync(new Uri("https://github.com/baciany/Noteix"));
        dialog.Content = new StackPanel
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
        };
        await dialog.ShowDialog(this);
    }
    private Window CreateDialog(string title, double width, double height)
    {
        var screen = Screens.ScreenFromWindow(this);
        var dialog = new Window
        {
            Title = title, Width = Math.Min(width, screen is null ? width : screen.WorkingArea.Width / screen.Scaling - 32),
            Height = Math.Min(height, screen is null ? height : screen.WorkingArea.Height / screen.Scaling - 32),
            CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false
        };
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
}
