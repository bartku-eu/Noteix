using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.Highlighting;
using Noteix.Core;
using Noteix.Editor;
using System.ComponentModel;
using System.Text.RegularExpressions;
namespace Noteix.Desktop.Views;

public partial class DocumentPane : UserControl
{
    public static readonly StyledProperty<DocumentBuffer?> BufferProperty = AvaloniaProperty.Register<DocumentPane, DocumentBuffer?>(nameof(Buffer));
    public DocumentBuffer? Buffer { get => GetValue(BufferProperty); set => SetValue(BufferProperty, value); }
    public TextEditor Editor => TextEditor;
    public event Action<TextEncoding>? ReopenRequested;
    public event Action? PreferencesChanged;
    public double BaseFontSize => baseSize;
    public bool? LineNumbersOverride { get; private set; }
    private DocumentBuffer? bound;
    private double baseSize = 14;
    private int zoom = 100;
    private int? previousMatch;
    private string? previousQuery;
    static DocumentPane() => BufferProperty.Changed.AddClassHandler<DocumentPane>((pane, _) => pane.BindBuffer());
    public DocumentPane()
    {
        InitializeComponent();
        Overview.Attach(TextEditor);
        SearchOverview.Attach(TextEditor);
        SizeChanged += (_, _) => PositionOverview();
        SearchBar.SizeChanged += (_, _) => PositionOverview();
        SearchBar.PropertyChanged += (_, e) => { if (e.Property == IsVisibleProperty) Avalonia.Threading.Dispatcher.UIThread.Post(PositionOverview); };
        Query.TextChanged += (_, _) => ScheduleMarkers();
        CaseSensitive.IsCheckedChanged += (_, _) => ScheduleMarkers();
        WholeWord.IsCheckedChanged += (_, _) => ScheduleMarkers();
        UseRegex.IsCheckedChanged += (_, _) => ScheduleMarkers();
        TextEditor.TextArea.Caret.PositionChanged += (_, _) => UpdateStatus();
        ActualThemeVariantChanged += (_, _) => { ApplyHighlighting(); StyleOverviewGlass(); };
        KeyDown += (_, e) =>
        {
            if (e.Key == Key.Escape && SearchBar.IsVisible) { HideSearch(this, e); e.Handled = true; }
        };
    }
    private void BindBuffer()
    {
        if (bound is not null)
        {
            bound.CaretOffset = TextEditor.CaretOffset; bound.ScrollOffset = TextEditor.VerticalOffset;
            bound.PropertyChanged -= BufferChanged;
        }
        bound = Buffer;
        TextEditor.Document = bound?.Document ?? new TextDocument();
        if (bound is not null)
        {
            bound.PropertyChanged += BufferChanged;
            TextEditor.CaretOffset = Math.Min(bound.CaretOffset, bound.Document.TextLength);
            TextEditor.ScrollToVerticalOffset(bound.ScrollOffset);
            TextEditor.ShowLineNumbers = LineNumbersOverride ?? bound.IsCode;
        }
        SearchBar.IsVisible = false;
        previousMatch = null;
        ApplyHighlighting(); UpdateStatus();
    }
    private void BufferChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(DocumentBuffer.Path) or nameof(DocumentBuffer.IsCode)) { TextEditor.ShowLineNumbers = LineNumbersOverride ?? Buffer?.IsCode ?? false; ApplyHighlighting(); }
        UpdateStatus();
        ScheduleMarkers();
    }
    private void ApplyHighlighting()
    {
        TextEditor.SyntaxHighlighting = SyntaxCatalog.Get(Buffer?.Path, ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark);
        TextEditor.TextArea.IndentationStrategy = Buffer?.Path is { } file && Path.GetExtension(file).Equals(".cs", StringComparison.OrdinalIgnoreCase)
         ? new AvaloniaEdit.Indentation.CSharp.CSharpIndentationStrategy(TextEditor.Options)
         : new AvaloniaEdit.Indentation.DefaultIndentationStrategy();
        LanguageStatus.Text = TextEditor.SyntaxHighlighting?.Name ?? (Buffer?.IsCode == true ? Path.GetExtension(Buffer.Path)!.TrimStart('.').ToUpperInvariant() : "Tekst");
    }
    private void UpdateStatus()
    {
        CaretStatus.Text = $"Wiersz {TextEditor.TextArea.Caret.Line}, kolumna {TextEditor.TextArea.Caret.Column}";
        if (Buffer is null) return;
        EncodingButton.Content = EncodingLabel(Buffer.Encoding) + (Buffer.IsGuessed ? " ≈" : "");
        LinesButton.Content = Buffer.LineEnding switch { LineEnding.Lf => "LF", LineEnding.Cr => "CR", LineEnding.Mixed => "Mieszane", _ => "CRLF" };
    }
    public static string EncodingLabel(TextEncoding encoding) => encoding switch { TextEncoding.Utf8 => "UTF-8", TextEncoding.Utf8Bom => "UTF-8 BOM", TextEncoding.Utf16LE => "UTF-16 LE", TextEncoding.Utf16BE => "UTF-16 BE", _ => "Windows-1250" };
    private SearchOptions Options => new(CaseSensitive.IsChecked == true, WholeWord.IsChecked == true, UseRegex.IsChecked == true);
    public void OpenSearch(bool replace)
    {
        previousMatch = null;
        SearchBar.IsVisible = true; ScheduleMarkers(); ReplaceRow.IsVisible = replace;
        if (TextEditor.SelectionLength > 0 && !TextEditor.SelectedText.Contains('\n')) Query.Text = TextEditor.SelectedText;
        Query.Focus(); Query.SelectAll();
    }
    private void SearchKey(object? sender, KeyEventArgs e) { if (e.Key == Key.Enter) { FindNext(sender, e); e.Handled = true; } else if (e.Key == Key.Escape) { HideSearch(sender, e); e.Handled = true; } }
    private void HideSearch(object? sender, RoutedEventArgs e) { SearchBar.IsVisible = false; Overview.SetMatches([]); SearchOverview.SetMatches([]); TextEditor.Focus(); }
    private void FindNext(object? sender, RoutedEventArgs e)
    {
        try
        {
            var start = TextEditor.SelectionStart + TextEditor.SelectionLength;
            if (TextEditor.SelectionLength == 0 && previousMatch == start && previousQuery == Query.Text) start = start < TextEditor.Document.TextLength ? start + 1 : 0;
            var match = TextSearch.Next(TextEditor.Text, Query.Text ?? "", Math.Min(start, TextEditor.Document.TextLength), Options);
            if (match is null) { SearchStatus.Text = "Nie znaleziono"; return; }
            TextEditor.Select(match.Value.Offset, match.Value.Length); TextEditor.ScrollToLine(TextEditor.Document.GetLineByOffset(match.Value.Offset).LineNumber);
            previousMatch = match.Value.Offset; previousQuery = Query.Text;
            SearchStatus.Text = "Znaleziono";
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException) { SearchStatus.Text = ex is RegexMatchTimeoutException ? "Wyszukiwanie trwało zbyt długo." : ex.Message; }
    }
    private void ReplaceOne(object? sender, RoutedEventArgs e)
    {
        try
        {
            var match = TextSearch.Next(TextEditor.Text, Query.Text ?? "", TextEditor.SelectionStart, Options);
            if (match is null) { SearchStatus.Text = "Nie znaleziono"; return; }
            if (match.Value.Offset != TextEditor.SelectionStart || match.Value.Length != TextEditor.SelectionLength) { TextEditor.Select(match.Value.Offset, match.Value.Length); return; }
            // Apply regex groups against the original full text, preserving anchors and lookbehind.
            var replacement = TextSearch.ReplaceAt(TextEditor.Text, Query.Text ?? "", Replacement.Text ?? "", match.Value, Options);
            TextEditor.Document.Replace(match.Value.Offset, match.Value.Length, replacement);
            TextEditor.Select(match.Value.Offset + replacement.Length, 0);
            if (match.Value.Length > 0 || replacement.Length > 0) previousMatch = null;
            FindNext(sender, e);
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException) { SearchStatus.Text = ex.Message; }
    }
    private void ReplaceAll(object? sender, RoutedEventArgs e)
    {
        try
        {
            var result = TextSearch.ReplaceAll(TextEditor.Text, Query.Text ?? "", Replacement.Text ?? "", Options);
            if (result.Count > 0) TextEditor.Document.Replace(0, TextEditor.Document.TextLength, result.Text);
            SearchStatus.Text = $"Zamieniono: {result.Count}";
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException) { SearchStatus.Text = ex.Message; }
    }
    private void ChooseEncoding(object? sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        foreach (var encoding in Enum.GetValues<TextEncoding>())
        {
            var item = new MenuItem { Header = "Zapisuj jako " + EncodingLabel(encoding) };
            item.Click += (_, _) => { if (Buffer is not null) Buffer.Encoding = encoding; }; menu.Items.Add(item);
        }
        var reopen = new MenuItem { Header = "Otwórz ponownie z kodowaniem" };
        foreach (var encoding in Enum.GetValues<TextEncoding>()) { var item = new MenuItem { Header = EncodingLabel(encoding) }; item.Click += (_, _) => ReopenRequested?.Invoke(encoding); reopen.Items.Add(item); }
        menu.Items.Add(new Separator()); menu.Items.Add(reopen); menu.Open(EncodingButton);
    }
    private void ChooseLines(object? sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        foreach (var ending in new[] { LineEnding.CrLf, LineEnding.Lf, LineEnding.Cr }) { var item = new MenuItem { Header = ending.ToString() }; item.Click += (_, _) => Buffer?.ConvertLines(ending); menu.Items.Add(item); }
        menu.Open(LinesButton);
    }
    public void ChangeZoom(int delta) { zoom = Math.Clamp(zoom + delta, 50, 250); TextEditor.FontSize = baseSize * zoom / 100; ZoomButton.Content = $"{zoom}%"; }
    private void ResetZoom(object? sender, RoutedEventArgs e) { zoom = 100; ChangeZoom(0); }
    public void ConfigurePreferences(string family, double size, bool wrap, bool? lineNumbers)
    {
        TextEditor.FontFamily = new Avalonia.Media.FontFamily(family); baseSize = size; TextEditor.WordWrap = wrap; LineNumbersOverride = lineNumbers;
        TextEditor.ShowLineNumbers = lineNumbers ?? Buffer?.IsCode ?? false; ChangeZoom(0);
    }
    public void SetFont(string family, double size) { TextEditor.FontFamily = new Avalonia.Media.FontFamily(family); baseSize = size; ChangeZoom(0); PreferencesChanged?.Invoke(); }
    public void ToggleWrap() { TextEditor.WordWrap = !TextEditor.WordWrap; PreferencesChanged?.Invoke(); }
    public void ToggleLineNumbers() { TextEditor.ShowLineNumbers = !TextEditor.ShowLineNumbers; LineNumbersOverride = TextEditor.ShowLineNumbers; PreferencesChanged?.Invoke(); }

    public bool MinimapEnabled { get; private set; }
    public void SetMinimap(bool enabled)
    {
        MinimapEnabled = enabled; Overview.ShowText = enabled;
        FloatingOverview.IsVisible = enabled; SearchOverview.IsVisible = !enabled;
        StyleOverviewGlass(); PositionOverview();
    }
    private void StyleOverviewGlass()
    {
        var dark = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
        MinimapGlass.Material = new Avalonia.Media.ExperimentalAcrylicMaterial
        {
            BackgroundSource = Avalonia.Media.AcrylicBackgroundSource.Digger,
            TintColor = Avalonia.Media.Color.Parse(dark ? "#202B3C" : "#EAF0F7"),
            TintOpacity = 0.38, MaterialOpacity = 0.6,
            FallbackColor = Avalonia.Media.Color.Parse(dark ? "#DD202B3C" : "#DDEAF0F7")
        };
    }
    private void PositionOverview()
    {
        var top = SearchBar.IsVisible ? Math.Max(14, SearchBar.Bounds.Bottom + 12) : 14;
        top = Math.Min(top, Math.Max(14, Bounds.Height - 94));
        FloatingOverview.Margin = new Thickness(0, top, 30, 14);
        FloatingOverview.Height = Math.Max(0, Math.Min(360, Bounds.Height - top - 14));
    }
    public void ToggleMinimap() { SetMinimap(!MinimapEnabled); PreferencesChanged?.Invoke(); }
    public Control DetachStatus()
    {
        PaneRoot.Children.Remove(StatusPanel);
        StatusPanel.IsVisible = true;
        StatusPanel.BorderThickness = new Thickness(0);
        return StatusPanel;
    }
    private Avalonia.Threading.DispatcherTimer? markerTimer;
    private void ScheduleMarkers()
    {
        markerTimer ??= new Avalonia.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
        markerTimer.Tick -= RefreshMarkers;
        markerTimer.Tick += RefreshMarkers;
        markerTimer.Stop(); markerTimer.Start();
    }
    private void RefreshMarkers(object? sender, EventArgs e)
    {
        markerTimer?.Stop();
        if (!SearchBar.IsVisible || string.IsNullOrEmpty(Query.Text)) { Overview.SetMatches([]); SearchOverview.SetMatches([]); return; }
        try
        {
            var matches = TextSearch.All(TextEditor.Text, Query.Text, Options);
            var lines = matches.Select(m => TextEditor.Document.GetLineByOffset(m.Offset).LineNumber).Distinct().ToArray();
            Overview.SetMatches(lines); SearchOverview.SetMatches(lines);
            SearchStatus.Text = $"Wyniki: {matches.Count}";
        }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException) { Overview.SetMatches([]); SearchOverview.SetMatches([]); SearchStatus.Text = "Sprawdź wyrażenie wyszukiwania."; }
    }
}
