using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.Views;
using Noteix.Desktop.ViewModels;
namespace Noteix.Core.Tests;
public sealed class InterfaceRevisionTests
{
    [AvaloniaTheory]
    [InlineData(640, false)] [InlineData(1280, true)]
    public void ToolbarAdaptsAndStatusHasOneParent(int width, bool labels)
    {
        var window = new MainWindow(new SettingsStore(System.IO.Path.Combine(System.IO.Path.GetTempPath(), Guid.NewGuid()+".json"))) { DataContext = new MainWindowViewModel() };
        window.Show();
        try
        {
            window.Width = width; window.UpdateLayout();
            Avalonia.Threading.Dispatcher.UIThread.RunJobs();
            Assert.Equal(!labels, window.Classes.Contains("compact"));
            var tools = window.FindControl<WrapPanel>("EditorTools")!;
            Assert.Equal(9, tools.Children.Count);
            Assert.DoesNotContain(tools.Children.OfType<Button>(), b => b.Tag as string == "Nowy plik");
            Assert.NotNull(window.FindControl<ContentControl>("UnifiedStatus")!.Content);
            var pane = window.FindControl<DocumentPane>("DocumentView")!;
            ((MainWindowViewModel)window.DataContext!).OpenDocument(new Noteix.Editor.DocumentBuffer());
            window.UpdateLayout();
            var editorWidth = pane.Editor.Bounds.Width;
            pane.SetMinimap(true); window.UpdateLayout(); Assert.True(pane.MinimapEnabled);
            Assert.Equal(editorWidth, pane.Editor.Bounds.Width);
            Assert.True(pane.FindControl<Border>("FloatingOverview")!.IsVisible);
            Assert.IsType<Avalonia.Media.VisualBrush>(pane.FindControl<Border>("MinimapBackdrop")!.Background);
            Assert.IsType<Avalonia.Media.SolidColorBrush>(pane.FindControl<Border>("MinimapGlass")!.Background);
            Assert.Equal(window.OffScreenMargin, window.FindControl<Grid>("WindowLayout")!.Margin);
            Assert.Equal(110, pane.FindControl<DocumentOverview>("Overview")!.Width);
            pane.ToggleMinimap(); Assert.False(pane.MinimapEnabled);
        }
        finally { window.Close(); }
    }
    [Fact] public void AllSearchResultsUseSameOptions()
    {
        var matches = TextSearch.All("one ONE stone one", "one", new(WholeWord:true));
        Assert.Equal(new[] {0,4,14}, matches.Select(m=>m.Offset));
    }
}
