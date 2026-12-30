using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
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

public sealed class RcReadinessTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-rc-" + Guid.NewGuid());
        public SettingsStore Store { get; }
        public MainWindowViewModel VM { get; } = new();
        public MainWindow Window { get; }
        public DocumentPane Pane => Window.FindControl<DocumentPane>("DocumentView")!;
        public Fixture(AppPalette palette = AppPalette.Default, AppTheme theme = AppTheme.Light)
        {
            Directory.CreateDirectory(Root); Store = new(Path.Combine(Root, "settings.json")); Store.Save(new() { Palette = palette, Theme = theme });
            Window = new MainWindow(Store) { DataContext = VM }; Window.Show();
        }
        public void Pump() { Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public void Dispose() { foreach (var dialog in Window.OwnedWindows.ToArray()) dialog.Close(); foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace); Window.Close(); Directory.Delete(Root, true); }
    }
    [AvaloniaFact] public void FontPickerUsesNamedFamiliesAndAppliesSelectionToBothViews()
    {
        using var f = new Fixture(); UiMenu.Invoke(f.Window, "Ustawienia…"); var dialog = Assert.Single(f.Window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<TabControl>().Single().SelectedIndex = 1; f.Pump();
        var picker = dialog.GetVisualDescendants().OfType<ComboBox>().Single(c => c.Name == "FontChoice");
        var clearedPreview = Assert.IsType<TextBlock>(picker.ItemTemplate!.Build(null)); Assert.Equal("", clearedPreview.Text);
        Assert.False(picker.IsEditable); Assert.True(picker.IsTextSearchEnabled); var names = Assert.IsType<string[]>(picker.ItemsSource); Assert.NotEmpty(names); Assert.Equal(names.Length, names.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.DoesNotContain(dialog.GetVisualDescendants().OfType<TextBox>(), box => box.Name == "FontChoice");
        picker.SelectedItem = names[^1]; dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Zastosuj czcionkę").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal(names[^1], f.Store.Load().FontFamily); Assert.Equal(names[^1], f.Pane.Editor.FontFamily.Name); Assert.Equal(names[^1], f.Window.FindControl<DocumentPane>("RightDocumentView")!.Editor.FontFamily.Name);
        for (var i = 0; i < 4; i++) { picker.IsDropDownOpen = true; f.Pump(); picker.SelectedIndex = i % 2 == 0 ? 0 : names.Length - 1; picker.IsDropDownOpen = false; f.Pump(); }
        Assert.Equal(new CornerRadius(10), picker.CornerRadius); dialog.Close();
    }
    [AvaloniaTheory]
    [InlineData(AppPalette.Default, AppTheme.Light)][InlineData(AppPalette.Default, AppTheme.Dark)]
    [InlineData(AppPalette.Graphite, AppTheme.Light)][InlineData(AppPalette.Graphite, AppTheme.Dark)]
    [InlineData(AppPalette.Ocean, AppTheme.Light)][InlineData(AppPalette.Ocean, AppTheme.Dark)]
    [InlineData(AppPalette.Plum, AppTheme.Light)][InlineData(AppPalette.Plum, AppTheme.Dark)]
    [InlineData(AppPalette.Sand, AppTheme.Light)][InlineData(AppPalette.Sand, AppTheme.Dark)]
    public void SearchPanelUsesPaletteAndOnlyLocalEditorBackdrop(AppPalette palette, AppTheme theme)
    {
        using var f = new Fixture(palette, theme); f.VM.OpenDocument(new DocumentBuffer(new("example.cs", new("class Example {}", TextEncoding.Utf8, false, LineEnding.CrLf), "hash")));
        f.Pane.OpenSearch(true); f.Pump();
        var glass = Assert.IsType<SolidColorBrush>(f.Pane.FindControl<Border>("SearchGlass")!.Background);
        var variant = theme == AppTheme.Dark ? ThemeVariant.Dark : ThemeVariant.Light;
        Assert.True(f.Window.Resources.ThemeDictionaries[variant].TryGetResource("TabSurface", variant, out var value)); var paletteColor = Assert.IsType<SolidColorBrush>(value).Color;
        Assert.InRange(glass.Color.A, (byte)200, (byte)250); Assert.Equal(paletteColor.R, glass.Color.R); Assert.Equal(paletteColor.G, glass.Color.G); Assert.Equal(paletteColor.B, glass.Color.B); Assert.NotEqual(Colors.Black, glass.Color);
        var backdrop = f.Pane.FindControl<Border>("SearchBackdrop")!; var brush = Assert.IsType<VisualBrush>(backdrop.Background); Assert.Same(f.Pane.Editor, brush.Visual); Assert.NotNull(backdrop.Effect);
        Assert.Equal(new CornerRadius(10), f.Pane.FindControl<TextBox>("Query")!.CornerRadius); Assert.False(f.Pane.Buffer!.IsModified);
    }
    [AvaloniaTheory][InlineData(480)][InlineData(640)][InlineData(1280)]
    public void FloatingSearchRemainsInsideEditorAndMovesMinimapBelow(int width)
    {
        using var f = new Fixture(); f.Window.Width = width; f.VM.OpenDocument(new DocumentBuffer()); f.Pane.SetMinimap(true); f.Pane.OpenSearch(true); f.Pump();
        var search = f.Pane.FindControl<Border>("SearchBar")!; var point = search.TranslatePoint(default, f.Pane)!.Value;
        Assert.True(point.X >= -1); Assert.True(point.X + search.Bounds.Width <= f.Pane.Bounds.Width + 1); Assert.True(point.Y >= 8);
        Assert.True(f.Pane.FindControl<Border>("FloatingOverview")!.Bounds.Top >= search.Bounds.Bottom);
    }
    [AvaloniaFact] public void StatusBarMinimapButtonTogglesBothPanesAndPersists()
    {
        using var f = new Fixture(); f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
        var status = f.Window.FindControl<ContentControl>("UnifiedStatus")!;
        var button = f.Window.FindControl<Button>("MinimapButton")!;
        Assert.True(button.IsVisible);
        var zoom = status.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "ZoomButton");
        Assert.False(f.Pane.MinimapEnabled);
        Assert.DoesNotContain("active", button.Classes);
        Assert.Equal("Pokaż minimapę", ToolTip.GetTip(button));
        var icon = button.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().Single();
        var palette = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[f.Window.ActualThemeVariant]!;
        Assert.Equal(((SolidColorBrush)palette["MutedInk"]!).Color, ((ISolidColorBrush)icon.Stroke!).Color);
        Assert.True(button.TranslatePoint(default, f.Window)!.Value.X > zoom.TranslatePoint(default, f.Window)!.Value.X);
        var statusBorder = (Border)f.Window.FindControl<Grid>("WindowLayout")!.Children[3];
        Assert.Equal(new Thickness(14, 0, 4, 4), statusBorder.Padding);
        Assert.Equal(new Thickness(10, 0, 24, 0), Assert.IsType<Border>(status.Content).Padding);
        var rowOrigin = statusBorder.TranslatePoint(default, f.Window)!.Value;
        var rowRight = rowOrigin.X + statusBorder.Bounds.Width;
        var rowBottom = rowOrigin.Y + statusBorder.Bounds.Height;
        var buttonRight = button.TranslatePoint(new Point(button.Bounds.Width, 0), f.Window)!.Value.X;
        var buttonBottom = button.TranslatePoint(new Point(0, button.Bounds.Height), f.Window)!.Value.Y;
        Assert.Equal(11, icon.Bounds.Width, 1);
        Assert.Equal(11, icon.Bounds.Height, 1);
        var iconBottom = icon.TranslatePoint(new Point(0, icon.Bounds.Height), f.Window)!.Value.Y;
        Assert.Equal(24, button.Bounds.Width, 1);
        Assert.InRange(rowRight - buttonRight, 3, 5);
        Assert.InRange(rowBottom - iconBottom, 7, 10);
        Assert.InRange(rowBottom - buttonBottom, 4, 6);
        var zoomCenter = zoom.TranslatePoint(new Point(0, zoom.Bounds.Height / 2), f.Window)!.Value.Y;
        var iconCenter = icon.TranslatePoint(new Point(0, icon.Bounds.Height / 2), f.Window)!.Value.Y;
        Assert.InRange(Math.Abs(iconCenter - zoomCenter), 0, 0.6);
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.True(f.Pane.MinimapEnabled);
        Assert.True(f.Pane.FindControl<Border>("FloatingOverview")!.IsVisible);
        Assert.False(f.Pane.FindControl<DocumentOverview>("SearchOverview")!.IsVisible);
        Assert.True(f.Window.FindControl<DocumentPane>("RightDocumentView")!.MinimapEnabled);
        Assert.True(f.Store.Load().Minimap);
        Assert.Contains("active", button.Classes);
        Assert.Equal("Ukryj minimapę", ToolTip.GetTip(button));
        Assert.Equal(((SolidColorBrush)palette["AccentInk"]!).Color, ((ISolidColorBrush)icon.Stroke!).Color);
        UiMenu.Invoke(f.Window, "Ustawienia…"); var dialog = Assert.Single(f.Window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<TabControl>().Single().SelectedIndex = 1; f.Pump();
        Assert.True(dialog.GetVisualDescendants().OfType<CheckBox>().Single(c => c.Name == "MinimapChoice").IsChecked);
        dialog.Close(); f.Pump();
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.False(f.Pane.MinimapEnabled);
        Assert.False(f.Window.FindControl<DocumentPane>("RightDocumentView")!.MinimapEnabled);
        Assert.False(f.Store.Load().Minimap);
        Assert.DoesNotContain("active", button.Classes);
        Assert.Equal("Pokaż minimapę", ToolTip.GetTip(button));
        Assert.False(f.Pane.FindControl<Border>("FloatingOverview")!.IsVisible);
        Assert.True(f.Pane.FindControl<DocumentOverview>("SearchOverview")!.IsVisible);
    }

    [AvaloniaFact] public void ScrollBarCornerSeparatorIsTransparent()
    {
        using var f = new Fixture();
        var text = string.Join("\n", Enumerable.Range(0, 80).Select(i => $"line {i + 1:000} — " + new string('x', 180)));
        f.VM.OpenDocument(new DocumentBuffer(new("wide.txt", new(text, TextEncoding.Utf8, false, LineEnding.Lf), "hash"))); f.Pump();
        var corner = f.Pane.Editor.GetVisualDescendants().OfType<Panel>().Single(p => p.Name == "PART_ScrollBarsSeparator");
        Assert.True(corner.Background is not ISolidColorBrush brush || brush.Color.A == 0);
    }

    [AvaloniaFact] public async Task RepeatedEditorAndSessionCyclesKeepExactTextAndSharedOwnership()
    {
        using var f = new Fixture(); var file = Path.Combine(f.Root, "stress.txt"); await File.WriteAllTextAsync(file, "Zażółć — baseline\r\n");
        var loaded = await new TextFileStore().ReadAsync(file); var original = loaded.Content.Text;
        await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(file); var buffer = f.VM.SelectedWorkspace!.Buffer!; f.VM.SelectedWorkspace.Split();
        for (var i = 0; i < 300; i++)
        {
            f.VM.SelectedWorkspace!.RightActive = i % 2 == 0; buffer.Document.Insert(0, "edit " + i); buffer.Document.UndoStack.Undo();
            Assert.Equal(original, buffer.Document.Text); Assert.False(buffer.IsModified); Assert.Same(buffer, f.Window.FindControl<DocumentPane>("RightDocumentView")!.Buffer);
            if (i % 30 == 0) { Assert.True(await f.Window.CheckpointAsync()); Assert.NotNull(SessionStore.Read(f.Window.CurrentSessionPath!)); }
        }
        Assert.Equal(original, await File.ReadAllTextAsync(file)); Assert.Single(f.VM.AllBuffers);
    }
}
