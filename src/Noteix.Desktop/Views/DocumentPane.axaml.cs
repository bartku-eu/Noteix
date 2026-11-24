using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using AvaloniaEdit;
using AvaloniaEdit.Document;
using AvaloniaEdit.TextMate;
using TextMateSharp.Grammars;
using Noteix.Core;
using Noteix.Editor;
using System.ComponentModel;
using System.Text.RegularExpressions;
namespace Noteix.Desktop.Views;

public partial class DocumentPane : UserControl
{
    public static readonly StyledProperty<DocumentBuffer?> BufferProperty = AvaloniaProperty.Register<DocumentPane, DocumentBuffer?>(nameof(Buffer));
    public DocumentBuffer? Buffer { get => GetValue(BufferProperty); set => SetValue(BufferProperty, value); }
    public static readonly StyledProperty<EditorPanel?> PanelProperty = AvaloniaProperty.Register<DocumentPane, EditorPanel?>(nameof(Panel));
    public EditorPanel? Panel { get => GetValue(PanelProperty); set => SetValue(PanelProperty, value); }
    private EditorPanel? boundPanel;
    private TextMate.Installation? textMate;
    private readonly XamlMarkupColorizer markupColorizer;
    private readonly NoteixGrammarOptions grammarOptions = new(ThemeName.LightPlus);
    private readonly DifferenceRenderer differenceRenderer = new();
    public int DifferenceLineCount => differenceRenderer.LineCount;
    public void SetDifferences(ComparisonResult? result, bool right, int selected = -1)
    {
        differenceRenderer.Set(result is null ? [] : right ? result.RightLines : result.LeftLines, result?.Hunks ?? [], right);
        differenceRenderer.SelectedIndex = selected;
        TextEditor.TextArea.TextView.InvalidateLayer(AvaloniaEdit.Rendering.KnownLayer.Background);
        Overview.SetDifferences(result is null ? [] : right ? result.RightLines : result.LeftLines);
        SearchOverview.SetDifferences(result is null ? [] : right ? result.RightLines : result.LeftLines);
    }
    public void GoToDifference(int line) { line = Math.Clamp(line, 1, TextEditor.Document.LineCount); TextEditor.CaretOffset = TextEditor.Document.GetLineByNumber(line).Offset; TextEditor.ScrollToLine(line); }
    public string? GrammarScope => SyntaxCatalog.Scope(Buffer?.Path);
    public TextEditor Editor => TextEditor;
    public void ScrollToOffsets(double horizontal, double vertical)
    {
        TextEditor.ApplyTemplate();
        if (TextEditor.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault() is { } viewer) viewer.Offset = new Vector(horizontal, vertical);
    }
    private int bindingRevision;
    public void SavePosition()
    {
        if (bound is null) return;
        if (boundPanel is not null) boundPanel.Remember(bound, new(TextEditor.CaretOffset, TextEditor.SelectionStart, TextEditor.SelectionLength, TextEditor.HorizontalOffset, TextEditor.VerticalOffset));
        else { bound.CaretOffset = TextEditor.CaretOffset; bound.ScrollOffset = TextEditor.VerticalOffset; }
    }
    private void BindPanel()
    {
        SavePosition();
        if (boundPanel is not null) { boundPanel.PropertyChanged -= PanelChanged; boundPanel.RestoreRequested -= RestorePosition; }
        if (bound is not null) bound.PropertyChanged -= BufferChanged;
        bound = null; boundPanel = Panel;
        if (boundPanel is not null) { boundPanel.PropertyChanged += PanelChanged; boundPanel.RestoreRequested += RestorePosition; }
        Buffer = boundPanel?.Buffer;
        if (!ReferenceEquals(bound, Buffer)) BindBuffer();
    }
    private void RestorePosition() { if (bound is not null) bound.PropertyChanged -= BufferChanged; bound = null; BindBuffer(); }
    private void PanelChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName == nameof(EditorPanel.Buffer)) Buffer = boundPanel?.Buffer; }
    public void ReleaseResources() { bindingRevision++; SavePosition(); markerTimer?.Stop(); textMate?.Dispose(); textMate = null; if (boundPanel is not null) { boundPanel.PropertyChanged -= PanelChanged; boundPanel.RestoreRequested -= RestorePosition; } if (bound is not null) bound.PropertyChanged -= BufferChanged; }

    public event Action<TextEncoding>? ReopenRequested;
    public event Action? PreferencesChanged;
    public AppPalette Palette { get; private set; }
    public double HorizontalScrollSpeed { get; set; } = 3;
    public int ZoomPercent => zoom;
    private double wheelZoomRemainder;
    public void ConfigurePalette(AppPalette palette) { Palette = palette; ApplyHighlighting(); StyleOverviewGlass(); }
    private void WheelChanged(object? sender, PointerWheelEventArgs e)
    {
        if (Buffer is null || e.Handled) return;
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) && e.Delta.Y != 0)
        {
            wheelZoomRemainder += e.Delta.Y;
            var steps = (int)wheelZoomRemainder;
            if (steps != 0) { wheelZoomRemainder -= steps; ChangeZoom(steps * 10); }
            e.Handled = true; return;
        }
        if (e.Delta.X != 0 && !TextEditor.WordWrap)
        {
            ScrollToOffsets(TextEditor.HorizontalOffset - e.Delta.X * 48 * HorizontalScrollSpeed, TextEditor.VerticalOffset);
            e.Handled = true;
        }
    }
    public double BaseFontSize => baseSize;
    public bool? LineNumbersOverride { get; private set; }
    private DocumentBuffer? bound;
    private double baseSize = 14;
    private int zoom = 100;
    private int? previousMatch;
    private string? previousQuery;
    static DocumentPane()
    {
        BufferProperty.Changed.AddClassHandler<DocumentPane>((pane, _) => pane.BindBuffer());
        PanelProperty.Changed.AddClassHandler<DocumentPane>((pane, _) => pane.BindPanel());
    }
    public DocumentPane()
    {
        InitializeComponent();
        TextEditor.TextArea.TextView.BackgroundRenderers.Add(differenceRenderer);
        markupColorizer = new XamlMarkupColorizer(() => Buffer?.Path, () => ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark);
        TextEditor.TextArea.TextView.LineTransformers.Add(markupColorizer);
        AddHandler(PointerWheelChangedEvent, WheelChanged, RoutingStrategies.Tunnel);
        LayoutUpdated += (_, _) => { UpdateOverviewBackdrop(); UpdateSearchBackdrop(); };
        FloatingOverview.SizeChanged += (_, _) => UpdateOverviewBackdrop();
        TextEditor.TextArea.TextView.ScrollOffsetChanged += (_, _) => { MinimapBackdrop.InvalidateVisual(); SearchBackdrop.InvalidateVisual(); };
        TextEditor.TextChanged += (_, _) => { MinimapBackdrop.InvalidateVisual(); SearchBackdrop.InvalidateVisual(); };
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
            SavePosition();
            bound.PropertyChanged -= BufferChanged;
        }
        SetDifferences(null, false);
        bindingRevision++; bound = Buffer;
        TextEditor.Document = bound?.Document ?? new TextDocument();
        if (bound is not null)
        {
            bound.PropertyChanged += BufferChanged;
            var state = boundPanel?.Position(bound);
            TextEditor.CaretOffset = Math.Clamp(state?.Caret ?? bound.CaretOffset, 0, bound.Document.TextLength);
            if (state is not null) TextEditor.Select(Math.Clamp(state.SelectionStart, 0, bound.Document.TextLength), Math.Min(state.SelectionLength, bound.Document.TextLength - Math.Clamp(state.SelectionStart, 0, bound.Document.TextLength)));
            if (state is not null) TextEditor.CaretOffset = Math.Clamp(state.Caret, 0, bound.Document.TextLength);
            var horizontal = state?.Horizontal ?? 0; var vertical = state?.Vertical ?? bound.ScrollOffset;
            ScrollToOffsets(horizontal, vertical);
            var revision = ++bindingRevision;
            Avalonia.Threading.Dispatcher.UIThread.Post(() => { if (revision == bindingRevision) ScrollToOffsets(horizontal, vertical); }, Avalonia.Threading.DispatcherPriority.Loaded);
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
        textMate ??= TextEditor.InstallTextMate(grammarOptions);
        textMate.SetTheme(grammarOptions.LoadTheme(ThemeCatalog.Syntax(Palette, ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark)));
        textMate.SetGrammar(SyntaxCatalog.Scope(Buffer?.Path));
        TextEditor.TextArea.TextView.LineTransformers.Remove(markupColorizer);
        TextEditor.TextArea.TextView.LineTransformers.Add(markupColorizer);
        var dark = ActualThemeVariant == Avalonia.Styling.ThemeVariant.Dark;
        var customOceanDark = Palette == AppPalette.Ocean && dark;
        TextEditor.Background = new Avalonia.Media.SolidColorBrush(customOceanDark
            ? ThemeCatalog.EditorSurface(Palette, dark)
            : Avalonia.Media.Color.Parse(textMate.TryGetThemeColor("editor.background", out var background) ? background : dark ? "#1E1E1E" : "#FFFFFF"));
        PaneRoot.Background = TextEditor.Background;
        TextEditor.Foreground = new Avalonia.Media.SolidColorBrush(customOceanDark
            ? ThemeCatalog.EditorText(Palette, dark)
            : Avalonia.Media.Color.Parse(textMate.TryGetThemeColor("editor.foreground", out var foreground) ? foreground : dark ? "#D4D4D4" : "#202020"));
        TextEditor.TextArea.IndentationStrategy = Buffer?.Path is { } file && Path.GetExtension(file).Equals(".cs", StringComparison.OrdinalIgnoreCase)
         ? new AvaloniaEdit.Indentation.CSharp.CSharpIndentationStrategy(TextEditor.Options)
         : new AvaloniaEdit.Indentation.DefaultIndentationStrategy();
        LanguageStatus.Text = SyntaxCatalog.Name(Buffer?.Path);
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
        SearchBar.IsVisible = true; ScheduleMarkers(); ReplaceRow.IsVisible = replace; UpdateSearchBackdrop();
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
        MinimapGlass.Background = new Avalonia.Media.SolidColorBrush(Avalonia.Media.Color.Parse(dark ? "#78202B3C" : "#70EAF0F7"));
        UpdateOverviewBackdrop();
    }
    private Rect? backdropRegion;
    private void UpdateOverviewBackdrop()
    {
        if (!MinimapEnabled || FloatingOverview.Bounds.Width <= 0 || FloatingOverview.Bounds.Height <= 0) return;
        var origin = FloatingOverview.TranslatePoint(default, TextEditor) ?? default;
        var region = new Rect(origin, FloatingOverview.Bounds.Size);
        if (backdropRegion == region) return;
        backdropRegion = region;
        MinimapBackdrop.Background = new Avalonia.Media.VisualBrush
        {
            Visual = TextEditor,
            SourceRect = new RelativeRect(region, RelativeUnit.Absolute),
            Stretch = Avalonia.Media.Stretch.Fill
        };
    }

    private Rect? searchRegion;
    private void UpdateSearchBackdrop()
    {
        if (!SearchBar.IsVisible || SearchBar.Bounds.Width <= 0 || SearchBar.Bounds.Height <= 0) return;
        var origin = SearchBar.TranslatePoint(default, TextEditor) ?? default;
        var region = new Rect(origin, SearchBar.Bounds.Size);
        if (searchRegion == region) return;
        searchRegion = region;
        SearchBackdrop.Background = new Avalonia.Media.VisualBrush { Visual = TextEditor, SourceRect = new RelativeRect(region, RelativeUnit.Absolute), Stretch = Avalonia.Media.Stretch.Fill };
    }
    private void PositionOverview()
    {
        var top = SearchBar.IsVisible ? Math.Max(14, SearchBar.Bounds.Bottom + 12) : 14;
        top = Math.Min(top, Math.Max(14, Bounds.Height - 94));
        FloatingOverview.Margin = new Thickness(0, top, 30, 14);
        FloatingOverview.Height = Math.Max(0, Math.Min(360, Bounds.Height - top - 14));
        UpdateOverviewBackdrop();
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
