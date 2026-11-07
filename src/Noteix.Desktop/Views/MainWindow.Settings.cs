using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Noteix.Core;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private async void ShowSettings(object? sender, RoutedEventArgs e)
    {
        var dialog = (SettingsWindow)CreateDialog("Ustawienia", 540, 580);
        dialog.CanResize = true; dialog.MinWidth = 340; dialog.MinHeight = 280;
        var error = new TextBlock { TextWrapping = TextWrapping.Wrap, Foreground = Brushes.IndianRed };
        void Save()
        {
            ApplyTheme();
            foreach (var pane in new[] { DocumentView, RightDocumentView })
            {
                pane.ConfigurePreferences(settings.FontFamily, settings.FontSize, settings.WordWrap, settings.LineNumbers);
                pane.SetMinimap(settings.Minimap); pane.HorizontalScrollSpeed = settings.HorizontalScrollSpeed;
            }
            try { settingsStore.Save(settings); error.Text = ""; RefreshServices(); MarkSessionDirty(); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error.Text = "Nie udało się zapisać ustawień. " + ex.Message; }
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
        theme.SelectionChanged += (_, _) => { if (theme.SelectedIndex >= 0) { settings = settings with { Theme = (AppTheme)theme.SelectedIndex }; Save(); } };
        palette.SelectionChanged += (_, _) => { if (palette.SelectedIndex >= 0) { settings = settings with { Palette = (AppPalette)palette.SelectedIndex }; Save(); } };
        var speed = new NumericUpDown { Name = "HorizontalSpeed", Minimum = 1, Maximum = 8, Increment = 0.5m, Value = (decimal)settings.HorizontalScrollSpeed, FormatString = "0.0×" };
        speed.ValueChanged += (_, _) => { settings = settings with { HorizontalScrollSpeed = (double)(speed.Value ?? 3) }; Save(); };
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
            new TabItem { Header = "Wygląd", Content = new ScrollViewer { Content = Page(Label("Motyw aplikacji"), theme, Label("Paleta kolorystyczna"), palette, Label("Szybkość bocznej rolki (poziomo)"), speed) } },
            new TabItem { Header = "Edytor", Content = new ScrollViewer { Content = Page(Label("Czcionka"), family, Label("Rozmiar bazowy"), size, applyFont,
                Check("WrapChoice", "Zawijaj długie wiersze", settings.WordWrap, value => settings = settings with { WordWrap = value }),
                Label("Numery linii"), lines, Check("MinimapChoice", "Pokazuj minimapę dokumentu", settings.Minimap, value => settings = settings with { Minimap = value })) } },
            new TabItem { Header = "Pliki i sesje", Content = new ScrollViewer { Content = Page(
                Check("RestoreSessionChoice", "Przywracaj poprzednią sesję", settings.RestoreSession, value => settings = settings with { RestoreSession = value }),
                Check("RecoveryChoice", "Zapisuj kopie odzyskiwania", settings.RecoveryEnabled, value => settings = settings with { RecoveryEnabled = value }),
                Label("Kopie odzyskiwania są lokalne. Oryginalne pliki zapisujesz poleceniem Zapisz."),
                Check("MonitorChoice", "Wykrywaj zmiany plików na dysku", settings.MonitorFiles, value => settings = settings with { MonitorFiles = value }),
                Check("AutoReloadChoice", "Odświeżaj automatycznie pliki bez własnych zmian", settings.AutoReloadCleanFiles, value => settings = settings with { AutoReloadCleanFiles = value }), restore) } }
        } };
        var close = new Button { Content = "Zamknij", HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 8) }; close.Click += (_, _) => dialog.Close();
        var body = new Grid { RowDefinitions = new RowDefinitions("*,Auto,Auto") }; body.Children.Add(tabs); Grid.SetRow(error, 1); error.Margin = new Thickness(16, 0); body.Children.Add(error); Grid.SetRow(close, 2); body.Children.Add(close);
        dialog.Body.Content = body; await dialog.ShowDialog(this);
    }
}
