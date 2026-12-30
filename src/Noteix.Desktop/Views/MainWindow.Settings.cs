using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Noteix.Core;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private async Task RestartWindowForThemeAsync()
    {
        if (DataContext is not Noteix.Desktop.ViewModels.MainWindowViewModel viewModel
            || Application.Current?.ApplicationLifetime is not IClassicDesktopStyleApplicationLifetime desktop)
            return;

        await CheckpointAsync();
        var replacement = new MainWindow(settingsStore)
        {
            DataContext = viewModel,
            StartupPaths = [],
            SkipSessionRestoreOnStartup = true,
            Width = Width,
            Height = Height,
            WindowState = WindowState
        };

        // Set the replacement first so the desktop lifetime doesn't shut down between windows.
        desktop.MainWindow = replacement;
        replacement.Show();
        FinalizeSessionClose();
        allowClose = true;
        Close();
    }

    private async void ShowSettings(object? sender, RoutedEventArgs e) => await ShowSettingsAsync();
    private async void ShowHomeSettings(object? sender, RoutedEventArgs e) => await ShowSettingsAsync(3);
    private async Task ShowSettingsAsync(int initialTab = 0)
    {
        var dialog = (SettingsWindow)CreateDialog("Ustawienia", 620, 580);
        dialog.CanResize = true; dialog.MinWidth = 340; dialog.MinHeight = 280;
        var error = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.IndianRed };
        bool Save()
        {
            ApplyTheme();
            foreach (var pane in new[] { DocumentView, RightDocumentView })
            {
                pane.ConfigurePreferences(settings.FontFamily, settings.FontSize, settings.WordWrap, settings.LineNumbers);
                pane.SetMinimap(settings.Minimap); pane.SetIndentGuides(settings.ShowIndentGuides); pane.SetWhitespace(settings.ShowWhitespace); pane.HorizontalScrollSpeed = settings.HorizontalScrollSpeed;
            }
            UpdateMinimapButton(settings.Minimap);
            try { settingsStore.Save(settings); LoadRecentPaths(); error.Text = ""; RefreshServices(); MarkSessionDirty(); return true; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error.Text = "Nie udało się zapisać ustawień. " + ex.Message; return false; }
        }
        StackPanel Page(params Control[] controls) { var panel = new StackPanel { Margin = new Thickness(20), Spacing = 13 }; foreach (var control in controls) panel.Children.Add(control); return panel; }
        TextBlock Label(string text) => new() { Text = text, TextWrapping = TextWrapping.Wrap };
        CheckBox Check(string name, string text, bool selected, Action<bool> update)
        {
            var box = new CheckBox { Name = name, Content = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap }, IsChecked = selected, HorizontalContentAlignment = HorizontalAlignment.Stretch };
            Avalonia.Automation.AutomationProperties.SetName(box, text);
            box.IsCheckedChanged += (_, _) => { update(box.IsChecked == true); Save(); }; return box;
        }
        var theme = new ComboBox { Name = "ThemeChoice", ItemsSource = new[] { "Systemowy", "Jasny", "Ciemny" }, SelectedIndex = (int)settings.Theme, HorizontalAlignment = HorizontalAlignment.Stretch };
        var palette = new ComboBox { Name = "PaletteChoice", ItemsSource = ThemeCatalog.Names, SelectedIndex = (int)settings.Palette, HorizontalAlignment = HorizontalAlignment.Stretch };
        var selectedTheme = settings.Theme;
        var selectedPalette = settings.Palette;
        theme.SelectionChanged += (_, _) => { if (theme.SelectedIndex >= 0) selectedTheme = (AppTheme)theme.SelectedIndex; };
        palette.SelectionChanged += (_, _) => { if (palette.SelectedIndex >= 0) selectedPalette = (AppPalette)palette.SelectedIndex; };
        var restartAfterTheme = new CheckBox
        {
            Name = "RestartThemeChoice",
            Content = new TextBlock { Text = "Uruchom ponownie okno po zastosowaniu motywu", TextWrapping = TextWrapping.Wrap },
            IsChecked = false,
            HorizontalContentAlignment = HorizontalAlignment.Stretch
        };
        Avalonia.Automation.AutomationProperties.SetName(restartAfterTheme, "Uruchom ponownie okno po zastosowaniu motywu");
        var applyTheme = new Button { Name = "ApplyThemeButton", Content = "Zastosuj motyw", Classes = { "primary" }, HorizontalAlignment = HorizontalAlignment.Left };
        applyTheme.Click += async (_, _) =>
        {
            settings = settings with { Theme = selectedTheme, Palette = selectedPalette };
            if (!Save()) return;
            if (restartAfterTheme.IsChecked == true)
            {
                dialog.Close();
                await RestartWindowForThemeAsync();
            }
        };
        var speed = new NumericUpDown { Name = "HorizontalSpeed", Minimum = 1, Maximum = 8, Increment = 0.5m, Value = (decimal)settings.HorizontalScrollSpeed, FormatString = "0.0×" };
        speed.ValueChanged += (_, _) => { settings = settings with { HorizontalScrollSpeed = (double)(speed.Value ?? 3) }; Save(); };
        var toolbarIcons = new ComboBox
        {
            Name = "ToolbarIconModeChoice", HorizontalAlignment = HorizontalAlignment.Stretch,
            ItemsSource = new[] { "Ikona i tekst (na małym oknie tylko ikona)", "Zawsze tylko ikony" },
            SelectedIndex = settings.ToolbarIconsOnly ? 1 : 0
        };
        toolbarIcons.SelectionChanged += (_, _) => { settings = settings with { ToolbarIconsOnly = toolbarIcons.SelectedIndex == 1 }; Save(); };
        var fonts = FontCatalog.Families(settings.FontFamily);
        var family = new ComboBox
        {
            Name = "FontChoice", ItemsSource = fonts, SelectedItem = fonts.First(name => name.Equals(FontCatalog.Primary(settings.FontFamily), StringComparison.OrdinalIgnoreCase)),
            IsTextSearchEnabled = true, MaxDropDownHeight = 320, HorizontalAlignment = HorizontalAlignment.Stretch,
            ItemTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((name, _) => new TextBlock { Text = name ?? "", FontFamily = string.IsNullOrWhiteSpace(name) ? FontFamily.Default : new FontFamily(name), FontSize = 14, TextTrimming = TextTrimming.CharacterEllipsis })
        };
        Avalonia.Automation.AutomationProperties.SetName(family, "Czcionka edytora");
        ToolTip.SetTip(family, "Wybierz czcionkę. Wpisz początek nazwy, aby szybko przejść do niej na liście.");
        var size = new NumericUpDown { Name = "FontSizeChoice", Minimum = 8, Maximum = 40, Value = (decimal)settings.FontSize };
        var applyFont = new Button { Content = "Zastosuj czcionkę" };
        applyFont.Click += (_, _) => { if (family.SelectedItem is string selectedFont) { settings = settings with { FontFamily = selectedFont, FontSize = (double)(size.Value ?? 14) }; Save(); } };
        var lines = new ComboBox { Name = "LineNumbersChoice", ItemsSource = new[] { "Automatycznie dla kodu", "Zawsze pokazuj", "Ukryj" }, SelectedIndex = settings.LineNumbers is null ? 0 : settings.LineNumbers.Value ? 1 : 2, HorizontalAlignment = HorizontalAlignment.Stretch };
        lines.SelectionChanged += (_, _) => { settings = settings with { LineNumbers = lines.SelectedIndex == 0 ? null : lines.SelectedIndex == 1 }; Save(); };
        var restore = new Button { Content = "Przywróć zapisaną sesję…" };
        restore.Click += async (_, _) => { dialog.Close(); await FileAction(() => RestorePreviousSessionAsync(true)); };
        // Keep the mouse control on the first page for quick access, and preferences together by purpose.
        var tabs = new TabControl { Name = "SettingsSections", ItemsSource = new[]
        {
            new TabItem { Header = "Wygląd", Content = new ScrollViewer { Content = Page(Label("Motyw aplikacji"), theme, Label("Paleta kolorystyczna"), palette, applyTheme, restartAfterTheme, Label("Szybkość bocznej rolki (poziomo)"), speed, Label("Ikony nad edytorem"), toolbarIcons) } },
            new TabItem { Header = "Edytor", Content = new ScrollViewer { Content = Page(Label("Czcionka"), family, Label("Rozmiar bazowy"), size, applyFont,
                Check("WrapChoice", "Zawijaj długie wiersze", settings.WordWrap, value => settings = settings with { WordWrap = value }),
                Label("Numery linii"), lines, Check("MinimapChoice", "Pokazuj minimapę dokumentu", settings.Minimap, value => settings = settings with { Minimap = value }),
                Check("IndentGuidesChoice", "Pokazuj prowadnice wcięć", settings.ShowIndentGuides, value => settings = settings with { ShowIndentGuides = value }),
                Check("WhitespaceChoice", "Pokazuj białe znaki (spacje i taby)", settings.ShowWhitespace, value => settings = settings with { ShowWhitespace = value }),
                Check("TrimOnSaveChoice", "Usuwaj końcowe spacje przy zapisie", settings.TrimTrailingWhitespaceOnSave, value => settings = settings with { TrimTrailingWhitespaceOnSave = value })) } },
            new TabItem { Header = "Pliki i sesje", Content = new ScrollViewer { Content = Page(
                Check("RestoreSessionChoice", "Przywracaj poprzednią sesję", settings.RestoreSession, value => settings = settings with { RestoreSession = value }),
                Check("RecoveryChoice", "Zapisuj kopie odzyskiwania", settings.RecoveryEnabled, value => settings = settings with { RecoveryEnabled = value }),
                Label("Kopie odzyskiwania są lokalne. Oryginalne pliki zapisujesz poleceniem Zapisz."),
                Check("MonitorChoice", "Wykrywaj zmiany plików na dysku", settings.MonitorFiles, value => settings = settings with { MonitorFiles = value }),
                Check("AutoReloadChoice", "Odświeżaj automatycznie pliki bez własnych zmian", settings.AutoReloadCleanFiles, value => settings = settings with { AutoReloadCleanFiles = value }), restore) } },
            new TabItem { Header = "Strona główna", Content = new ScrollViewer { Content = Page(
                Label("Elementy widoczne na stronie głównej"),
                Check("ShowRecentFilesHomeChoice", "Pokazuj ostatnie pliki", settings.ShowRecentFilesOnHome, value => settings = settings with { ShowRecentFilesOnHome = value }),
                Check("ShowRecentFoldersHomeChoice", "Pokazuj ostatnie foldery", settings.ShowRecentFoldersOnHome, value => settings = settings with { ShowRecentFoldersOnHome = value }),
                Check("ShowFavoritesHomeChoice", "Pokazuj ulubione", settings.ShowFavoritesOnHome, value => settings = settings with { ShowFavoritesOnHome = value }),
                Label("Nowa karta"),
                Check("NewTabBlankChoice", "Nowa karta otwiera nowy pusty plik zamiast strony głównej", settings.NewTabOpensBlankDocument, value => settings = settings with { NewTabOpensBlankDocument = value })) } }
        } };
        tabs.SelectedIndex = Math.Clamp(initialTab, 0, 3);
        var close = new Button { Content = "Zamknij", HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 8) }; close.Click += (_, _) => dialog.Close();
        var body = new Grid { RowDefinitions = new RowDefinitions("*,Auto,Auto") }; body.Children.Add(tabs); Grid.SetRow(error, 1); error.Margin = new Thickness(16, 0); body.Children.Add(error); Grid.SetRow(close, 2); body.Children.Add(close);
        dialog.Body.Content = body; await dialog.ShowDialog(this);
    }
}
