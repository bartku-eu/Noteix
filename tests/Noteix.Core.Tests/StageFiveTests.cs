using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;
namespace Noteix.Core.Tests;

public sealed class StageFiveTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-stage5-" + Guid.NewGuid());
        public SettingsStore Store { get; }
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public DocumentPane Left => Window.FindControl<DocumentPane>("DocumentView")!;
        public DocumentPane Right => Window.FindControl<DocumentPane>("RightDocumentView")!;
        public Fixture(AppSettings? settings = null)
        {
            Directory.CreateDirectory(Root); Store = new(Path.Combine(Root, "settings.json")); if (settings is not null) Store.Save(settings);
            Window = new MainWindow(Store) { DataContext = VM }; Window.Show();
        }
        public DocumentBuffer Buffer(string name, string text) => new(new LoadedText(Path.Combine(Root, name), new(text, TextEncoding.Utf8, false, LineEnding.Lf), "hash"));
        public void Pump() { Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public Point In(DocumentPane pane) => pane.TranslatePoint(new Point(60, 80), Window)!.Value;
        public void Wheel(DocumentPane pane, Vector delta, RawInputModifiers modifiers = RawInputModifiers.None) { Window.MouseWheel(In(pane), delta, modifiers); Pump(); }
        public void Dispose() { foreach (var w in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(w); Window.Close(); Directory.Delete(Root, true); }
    }
    [AvaloniaFact] public async Task ComparisonHighlightsAndNavigatesWithoutChangingDocuments()
    {
        using var f = new Fixture(); var a = f.Buffer("a.cs", "one\ntwo\nanchor\nfour"); var b = f.Buffer("b.cs", "ONE\ntwo\nanchor\nFOUR");
        f.Window.CompareDocuments(a, b); await f.Window.ComparisonWork; f.Pump();
        Assert.True(f.VM.SelectedWorkspace!.IsSplit); Assert.True(f.VM.SelectedWorkspace.ComparisonEnabled); Assert.Equal(2, f.Left.DifferenceLineCount); Assert.Equal(2, f.Right.DifferenceLineCount);
        Assert.False(a.IsModified); Assert.False(b.IsModified);
        f.Window.KeyPressQwerty(PhysicalKey.F7, RawInputModifiers.None); f.Window.KeyReleaseQwerty(PhysicalKey.F7, RawInputModifiers.None);
        Assert.Contains("Różnica 1", f.VM.SelectedWorkspace.ComparisonMessage);
        f.Window.FindControl<Button>("NextDifferenceButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(4, f.Left.Editor.TextArea.Caret.Line); Assert.Equal(4, f.Right.Editor.TextArea.Caret.Line);
        f.Window.FindControl<Button>("NextDifferenceButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); Assert.Equal(1, f.Left.Editor.TextArea.Caret.Line);
    }
    [AvaloniaFact] public async Task EditingAndUndoRefreshComparisonAndRejectStaleResults()
    {
        using var f = new Fixture(); var a = f.Buffer("a.txt", "same"); var b = f.Buffer("b.txt", "other"); f.Window.CompareDocuments(a, b);
        b.Document.Text = "same"; await f.Window.ComparisonWork; Assert.Equal(0, f.Right.DifferenceLineCount); Assert.Contains("identyczne", f.VM.SelectedWorkspace!.ComparisonMessage);
        b.Document.UndoStack.Undo(); await f.Window.ComparisonWork; Assert.Equal(1, f.Right.DifferenceLineCount);
        b.Document.Text = "new"; f.VM.AddWorkspaceCommand.Execute(null); await f.Window.ComparisonWork; Assert.Equal(0, f.Left.DifferenceLineCount); Assert.Equal(0, f.Right.DifferenceLineCount);
    }
    [AvaloniaFact] public async Task ComparisonOfSharedBufferAndClosingPaneAreSafe()
    {
        using var f = new Fixture(); var a = f.Buffer("same.txt", "abc"); a.Document.Insert(0, "dirty "); f.Window.CompareDocuments(a, a); await f.Window.ComparisonWork;
        Assert.Same(f.Left.Editor.Document, f.Right.Editor.Document); Assert.Equal(0, f.Left.DifferenceLineCount); Assert.True(a.IsModified);
        f.VM.SelectedWorkspace!.ClosePanel(true); Assert.False(f.VM.SelectedWorkspace.ComparisonEnabled); Assert.Contains(a, f.VM.AllBuffers); Assert.Equal(0, f.Left.DifferenceLineCount);
    }
    [AvaloniaFact] public async Task ComparisonLimitIsShownAndEditorRemainsUsable()
    {
        using var f = new Fixture(); f.Window.CompareDocuments(f.Buffer("a.txt", new string('a', TextComparison.MaximumCharacters + 1)), f.Buffer("b.txt", "short"));
        await f.Window.ComparisonWork; Assert.Contains("10000", f.VM.SelectedWorkspace!.ComparisonMessage); Assert.False(f.Left.Editor.IsReadOnly); Assert.Equal(0, f.Left.DifferenceLineCount);
    }
    [AvaloniaFact] public async Task ActivatingAnotherPanelDoesNotResetComparisonNavigation()
    {
        using var f = new Fixture(); f.Window.CompareDocuments(f.Buffer("a.txt", "a"), f.Buffer("b.txt", "b")); await f.Window.ComparisonWork;
        f.Window.FindControl<Button>("NextDifferenceButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.VM.SelectedWorkspace!.RightActive = true; Assert.Contains("Różnica 1", f.VM.SelectedWorkspace.ComparisonMessage);
    }
    [AvaloniaFact] public async Task ComparisonDialogCancellationLeavesBuffersAndLayoutIntact()
    {
        using var f = new Fixture(); var a = f.Buffer("a.txt", "original"); a.Document.Insert(0, "dirty "); f.VM.OpenDocument(a);
        var workspace = f.VM.SelectedWorkspace; f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.Single(f.Window.OwnedWindows); dialog.Close(); await Task.Delay(20);
        Assert.Same(workspace, f.VM.SelectedWorkspace); Assert.False(workspace!.IsSplit); Assert.False(workspace.ComparisonEnabled); Assert.Equal("dirty original", a.Document.Text); Assert.True(a.IsModified);
    }
    [AvaloniaFact] public async Task ComparisonDialogCanUseOpenUnsavedDocumentsAndStopClearsMarks()
    {
        using var f = new Fixture(); var a = f.Buffer("a.txt", "left"); var b = f.Buffer("b.txt", "right"); a.Document.Insert(0, "dirty ");
        f.VM.OpenDocument(a); f.VM.OpenDocument(b); f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.Single(f.Window.OwnedWindows); var combos = dialog.GetVisualDescendants().OfType<ComboBox>().ToArray(); combos[0].SelectedIndex = 0; combos[1].SelectedIndex = 1;
        dialog.GetVisualDescendants().OfType<Button>().Single(button => button.Content as string == "Porównaj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        for (var i = 0; i < 100 && !f.VM.SelectedWorkspace!.ComparisonEnabled; i++) await Task.Delay(10);
        await f.Window.ComparisonWork; Assert.Same(a, f.Left.Buffer); Assert.Same(b, f.Right.Buffer); Assert.Equal(1, f.Left.DifferenceLineCount); Assert.True(a.IsModified);
        a.Document.UndoStack.Undo(); await f.Window.ComparisonWork; Assert.Equal("left", a.Document.Text);
        f.Window.FindControl<Border>("ComparisonBar")!.GetVisualDescendants().OfType<Button>().Single(button => button.Content as string == "×").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.False(f.VM.SelectedWorkspace!.ComparisonEnabled); Assert.Equal(0, f.Left.DifferenceLineCount); Assert.Equal(0, f.Right.DifferenceLineCount);
    }
    [AvaloniaFact] public void CtrlWheelZoomsOnlyHoveredPanelWithoutScrolling()
    {
        using var f = new Fixture(); var a = f.Buffer("long.txt", string.Join("\n", Enumerable.Range(0, 300))); f.VM.OpenDocument(a); f.VM.SelectedWorkspace!.Split(); f.Pump();
        f.Wheel(f.Right, new Vector(0, 1), RawInputModifiers.Control); Assert.Equal(110, f.Right.ZoomPercent); Assert.Equal(100, f.Left.ZoomPercent); Assert.True(f.VM.SelectedWorkspace.RightActive); Assert.Equal(0, f.Right.Editor.VerticalOffset);
        f.Wheel(f.Right, new Vector(0, -1), RawInputModifiers.Control); Assert.Equal(100, f.Right.ZoomPercent);
        f.Wheel(f.Left, new Vector(0, 0.5), RawInputModifiers.Control); Assert.Equal(100, f.Left.ZoomPercent); f.Wheel(f.Left, new Vector(0, 0.5), RawInputModifiers.Control); Assert.Equal(110, f.Left.ZoomPercent);
        for (var i = 0; i < 30; i++) f.Wheel(f.Left, new Vector(0, 1), RawInputModifiers.Control); Assert.Equal(250, f.Left.ZoomPercent);
        for (var i = 0; i < 30; i++) f.Wheel(f.Left, new Vector(0, -1), RawInputModifiers.Control); Assert.Equal(50, f.Left.ZoomPercent);
    }
    [AvaloniaFact] public void HorizontalWheelUsesAdjustableSpeedAndKeepsVerticalOffset()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("wide.txt", string.Join("\n", Enumerable.Repeat(new string('x', 600), 100)))); f.Pump();
        f.Left.HorizontalScrollSpeed = 1; f.Wheel(f.Left, new Vector(-1, 0)); var baseline = f.Left.Editor.HorizontalOffset; Assert.True(baseline > 0); Assert.Equal(0, f.Left.Editor.VerticalOffset);
        f.Left.ScrollToOffsets(0, 0); f.Left.HorizontalScrollSpeed = 3; f.Wheel(f.Left, new Vector(-1, 0)); Assert.InRange(f.Left.Editor.HorizontalOffset / baseline, 2.9, 3.1);
        f.Wheel(f.Left, new Vector(1, 0)); Assert.Equal(0, f.Left.Editor.HorizontalOffset);
        f.Wheel(f.Left, new Vector(0, -1)); Assert.True(f.Left.Editor.VerticalOffset > 0);
    }
    [AvaloniaTheory][InlineData(AppPalette.Default)][InlineData(AppPalette.Graphite)][InlineData(AppPalette.Ocean)][InlineData(AppPalette.Plum)][InlineData(AppPalette.Sand)]
    public void PalettesPersistAndKeepBothLightAndDarkModes(AppPalette palette)
    {
        using var f = new Fixture(new() { Theme = AppTheme.Light, Palette = palette, HorizontalScrollSpeed = 4 });
        f.VM.OpenDocument(f.Buffer("code.cs", "class Test {}")); f.Pump(); Assert.Equal(palette, f.Left.Palette); Assert.Equal(palette, f.Right.Palette); Assert.Equal(4, f.Left.HorizontalScrollSpeed); Assert.Equal(palette, f.Store.Load().Palette);
        Assert.Equal(ThemeVariant.Light, f.Window.ActualThemeVariant); Assert.NotEqual(ThemeCatalog.Syntax(palette, false), ThemeCatalog.Syntax(palette, true));
        f.Window.RequestedThemeVariant = ThemeVariant.Dark; f.Pump(); Assert.Equal(ThemeVariant.Dark, f.Left.ActualThemeVariant); Assert.False(f.Left.Buffer!.IsModified);
    }
    [AvaloniaFact] public void MinimapUsesOnlyLocalEditorAndTracksItsRegion()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("wide.txt", new string('x', 200))); f.Left.SetMinimap(true); f.Pump();
        var backdrop = f.Left.FindControl<Border>("MinimapBackdrop")!; var brush = Assert.IsType<VisualBrush>(backdrop.Background); Assert.Same(f.Left.Editor, brush.Visual); Assert.Equal(RelativeUnit.Absolute, brush.SourceRect.Unit);
        Assert.NotNull(backdrop.Effect); Assert.DoesNotContain(f.Left.GetVisualDescendants(), control => control is ExperimentalAcrylicBorder);
    }
    [AvaloniaFact] public void SettingsChangePaletteAndSpeedImmediately()
    {
        using var f = new Fixture(); UiMenu.Invoke(f.Window, "Ustawienia…"); var dialog = Assert.Single(f.Window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<ComboBox>().Single(c => c.Name == "PaletteChoice").SelectedIndex = (int)AppPalette.Ocean;
        dialog.GetVisualDescendants().OfType<Button>().Single(c => c.Name == "ApplyThemeButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        dialog.GetVisualDescendants().OfType<NumericUpDown>().Single(c => c.Name == "HorizontalSpeed").Value = 5;
        Assert.Equal(AppPalette.Ocean, f.Left.Palette); Assert.Equal(AppPalette.Ocean, f.Right.Palette);
        Assert.Equal(f.Window.Resources.ThemeDictionaries[ThemeVariant.Light].TryGetResource("HomeSurface", ThemeVariant.Light, out var windowSurface), dialog.Resources.ThemeDictionaries[ThemeVariant.Light].TryGetResource("HomeSurface", ThemeVariant.Light, out var dialogSurface));
        Assert.Equal(((SolidColorBrush)windowSurface!).Color, ((SolidColorBrush)dialogSurface!).Color);
        Assert.Equal(5, f.Right.HorizontalScrollSpeed); Assert.Equal(5, f.Store.Load().HorizontalScrollSpeed); dialog.Close();
    }
    [Fact] public void InvalidPaletteAndScrollSpeedAreSanitized()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-palette-" + Guid.NewGuid()); Directory.CreateDirectory(root);
        try { var store = new SettingsStore(Path.Combine(root, "settings.json")); store.Save(new() { Theme = AppTheme.Dark, Palette = (AppPalette)99, HorizontalScrollSpeed = 100 }); var value = store.Load(); Assert.Equal(AppPalette.Default, value.Palette); Assert.Equal(AppTheme.Dark, value.Theme); Assert.Equal(8, value.HorizontalScrollSpeed); }
        finally { Directory.Delete(root, true); }
    }
}
