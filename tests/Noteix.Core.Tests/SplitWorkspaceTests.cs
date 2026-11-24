using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;
namespace Noteix.Core.Tests;

public sealed class SplitWorkspaceTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-split-" + Guid.NewGuid());
        public MainWindowViewModel VM { get; } = new();
        public MainWindow Window { get; }
        public DocumentPane Left => Window.FindControl<DocumentPane>("DocumentView")!;
        public DocumentPane Right => Window.FindControl<DocumentPane>("RightDocumentView")!;
        public HomeWorkspaceViewModel Workspace => VM.SelectedWorkspace!;
        public Fixture()
        {
            Directory.CreateDirectory(Root);
            Window = new MainWindow(new SettingsStore(Path.Combine(Root, "settings.json"))) { DataContext = VM }; Window.Show();
        }
        public string File(string name, string text) { var path = Path.Combine(Root, name); System.IO.File.WriteAllText(path, text); return path; }
        public void Pump() { Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public void Dispose() { foreach (var w in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(w); Window.Close(); Directory.Delete(Root, true); }
    }
    [AvaloniaFact]
    public async Task SharedDocumentHasIndependentCaretsAndSharedUndo()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("same.cs", "class Sample {}"));
        f.Left.Editor.CaretOffset = 2; f.Workspace.Split(); f.Pump();
        Assert.Same(f.Left.Editor.Document, f.Right.Editor.Document);
        f.Right.Editor.CaretOffset = 10; Assert.Equal(2, f.Left.Editor.CaretOffset);
        f.Right.Editor.Document.Insert(0, "// new\n"); Assert.Contains("// new", f.Left.Editor.Text);
        f.Left.Editor.Undo(); Assert.Equal("class Sample {}", f.Right.Editor.Text); Assert.False(f.Workspace.Buffer!.IsModified);
        f.Right.Editor.Redo(); Assert.True(f.Workspace.Buffer.IsModified);
    }
    [AvaloniaFact]
    public async Task RightPanelKeepsHistoryAndRoutesSearchUndoAndSave()
    {
        using var f = new Fixture(); var a = f.File("a.cs", "class A {}"); var b = f.File("b.css", "body {}"); var c = f.File("c.tsx", "const A = <div />;");
        await f.Window.OpenPathAsync(a); f.Workspace.Split(); f.Workspace.RightActive = true;
        await f.Window.OpenPathAsync(b); f.Right.Editor.CaretOffset = 4;
        await f.Window.OpenPathAsync(c); f.Workspace.NavigateHistory(-1);
        Assert.Equal(b, f.Right.Buffer!.Path); Assert.Equal(a, f.Left.Buffer!.Path); Assert.Equal(4, f.Right.Editor.CaretOffset); Assert.Single(f.VM.Workspaces);
        f.Window.KeyPressQwerty(PhysicalKey.F, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.F, RawInputModifiers.Control);
        Assert.True(f.Right.FindControl<Border>("SearchBar")!.IsVisible); Assert.False(f.Left.FindControl<Border>("SearchBar")!.IsVisible);
        f.Right.Editor.Document.Insert(0, "/* edit */");
        f.Window.FindControl<WrapPanel>("EditorTools")!.Children.OfType<Button>().Single(b => b.Tag as string == "Cofnij").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal("body {}", f.Right.Editor.Text);
        f.Right.Editor.Document.Insert(0, "/* saved */");
        f.Window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.S, RawInputModifiers.Control);
        for (var i = 0; i < 100 && f.Right.Buffer.IsModified; i++) await Task.Delay(10);
        Assert.Equal("/* saved */body {}", await System.IO.File.ReadAllTextAsync(b)); Assert.Equal("class A {}", await System.IO.File.ReadAllTextAsync(a));
        Assert.Same(f.Right.FindControl<Border>("StatusPanel"), f.Window.FindControl<ContentControl>("UnifiedStatus")!.Content);
    }
    [AvaloniaFact]
    public async Task ClosingPaneKeepsDirtyBufferAndCloseGuard()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("a.txt", "left")); f.Workspace.Split(); f.Workspace.RightActive = true;
        await f.Window.OpenPathAsync(f.File("b.txt", "right")); var dirty = f.Right.Buffer!; dirty.Document.Text = "keep me";
        f.Workspace.ClosePanel(true); f.Pump(); Assert.False(f.Workspace.IsSplit); Assert.Contains(dirty, f.Workspace.AllBuffers); Assert.Contains("•", f.Workspace.Title);
        f.Window.Close(); Assert.True(f.Window.IsVisible); var dialog = Assert.Single(f.Window.OwnedWindows); dialog.Close(); await Task.Delay(20);
        Assert.True(f.Window.IsVisible); Assert.Equal("keep me", dirty.Document.Text);
        Assert.True(f.Left.Editor.Bounds.Width > 700);
    }
    [AvaloniaFact]
    public async Task WorkspaceSwitchRestoresBothSelectionsAndCaretDirections()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("text.txt", "0123456789 abcdefghijklmnopqrstuvwxyz"));
        var workspace = f.Workspace; workspace.Split(); f.Left.Editor.Select(2, 4); f.Left.Editor.CaretOffset = 2; f.Right.Editor.Select(12, 3);
        f.VM.AddWorkspaceCommand.Execute(null); f.VM.SelectedWorkspace = workspace; f.Pump();
        Assert.Equal(2, f.Left.Editor.SelectionStart); Assert.Equal(4, f.Left.Editor.SelectionLength); Assert.Equal(2, f.Left.Editor.CaretOffset);
        Assert.Equal(12, f.Right.Editor.SelectionStart); Assert.Equal(3, f.Right.Editor.SelectionLength);
    }
    [AvaloniaFact]
    public async Task SplitCanOpenFolderFileWithoutReplacingOtherPane()
    {
        using var f = new Fixture(); var a = f.File("a.cs", "class A {}"); var b = f.File("b.axaml", "<Window />");
        await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(a);
        f.Workspace.Split(); f.Workspace.RightActive = true; await f.Window.OpenPathAsync(b); f.Pump();
        Assert.Equal(a, f.Left.Buffer!.Path); Assert.Equal(b, f.Right.Buffer!.Path); Assert.Equal("text.xml", f.Right.GrammarScope); Assert.Single(f.VM.Workspaces);
        f.Window.Width = 480; f.Pump(); Assert.True(f.Left.Bounds.Width >= 70); Assert.True(f.Right.Bounds.Width >= 70);
    }
    [AvaloniaFact]
    public async Task ScrollSyncIsOptionalAndUsesRelativeProgress()
    {
        using var f = new Fixture(); var a = f.File("long.txt", string.Join("\n", Enumerable.Range(0, 500))); var b = f.File("longer.txt", string.Join("\n", Enumerable.Range(0, 1000)));
        await f.Window.OpenPathAsync(a); f.Workspace.Split(); f.Workspace.RightActive = true; await f.Window.OpenPathAsync(b); f.Workspace.RightActive = false; f.Left.Editor.Focus(); f.Pump(); await Task.Delay(30); f.Pump();
        f.Left.ScrollToOffsets(0, 1000); f.Pump(); Assert.Equal(0, f.Right.Editor.VerticalOffset);
        f.Workspace.SynchronizeScrolling = true; f.Left.ScrollToOffsets(0, 2000); f.Pump();
        Assert.True(f.Right.Editor.VerticalOffset > f.Left.Editor.VerticalOffset, $"Left {f.Left.Editor.VerticalOffset}/{f.Left.Editor.ExtentHeight}/{f.Left.Editor.ViewportHeight} right {f.Right.Editor.VerticalOffset}/{f.Right.Editor.ExtentHeight}/{f.Right.Editor.ViewportHeight} activeRight {f.Workspace.RightActive}");
        var leftProgress = f.Left.Editor.VerticalOffset / (f.Left.Editor.ExtentHeight - f.Left.Editor.ViewportHeight);
        var rightProgress = f.Right.Editor.VerticalOffset / (f.Right.Editor.ExtentHeight - f.Right.Editor.ViewportHeight);
        Assert.InRange(Math.Abs(leftProgress - rightProgress), 0, 0.02);
        f.Workspace.SynchronizeScrolling = false; var offset = f.Right.Editor.VerticalOffset; f.Left.ScrollToOffsets(0, 0); f.Pump(); Assert.Equal(offset, f.Right.Editor.VerticalOffset);
    }
    [AvaloniaFact]
    public async Task ContextClickDoesNotReplaceActiveDocument()
    {
        using var f = new Fixture(); var a = f.File("a.cs", "class A {}"); var b = f.File("b.axaml", "<Window />");
        await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(a); f.Workspace.Split(); f.Pump();
        var tree = f.Window.FindControl<TreeView>("ProjectTree")!;
        var target = tree.GetVisualDescendants().OfType<TreeViewItem>().Single(i => i.DataContext is FolderNode node && node.Path == b);
        var point = target.TranslatePoint(new Point(60, 15), f.Window)!.Value;
        f.Window.MouseDown(point, MouseButton.Right); f.Window.MouseUp(point, MouseButton.Right); f.Pump();
        Assert.Equal(a, f.Left.Buffer!.Path); Assert.Equal(a, f.Right.Buffer!.Path);
    }
    [AvaloniaFact]
    public async Task ScrollPositionsSurviveWorkspaceSwitchAndPaneClosePromotesRight()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("long.txt", string.Join("\n", Enumerable.Range(0, 500)))); f.Workspace.Split(); f.Pump();
        var workspace = f.Workspace; f.Left.ScrollToOffsets(0, 800); f.Right.ScrollToOffsets(0, 1600); f.Pump();
        var left = f.Left.Editor.VerticalOffset; var right = f.Right.Editor.VerticalOffset; Assert.True(left > 0); Assert.True(right > left);
        f.VM.AddWorkspaceCommand.Execute(null); f.VM.SelectedWorkspace = workspace; f.Pump();
        Assert.InRange(Math.Abs(f.Left.Editor.VerticalOffset - left), 0, 1); Assert.InRange(Math.Abs(f.Right.Editor.VerticalOffset - right), 0, 1);
        f.Right.SavePosition(); workspace.ClosePanel(false); f.Pump();
        Assert.InRange(Math.Abs(f.Left.Editor.VerticalOffset - right), 0, 1);
    }
    [AvaloniaFact]
    public async Task PanelProportionsSurviveActivationAndWorkspaceSwitch()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("a.txt", "text")); var workspace = f.Workspace; workspace.Split(); f.Pump();
        var layout = f.Window.FindControl<Grid>("SplitLayout")!;
        layout.ColumnDefinitions[0].Width = new GridLength(2, GridUnitType.Star); layout.ColumnDefinitions[2].Width = new GridLength(3, GridUnitType.Star); f.Pump();
        workspace.RightActive = true; f.Pump(); Assert.Equal(3, layout.ColumnDefinitions[2].Width.Value);
        f.VM.AddWorkspaceCommand.Execute(null); f.VM.SelectedWorkspace = workspace; f.Pump();
        Assert.Equal(2, layout.ColumnDefinitions[0].Width.Value); Assert.Equal(3, layout.ColumnDefinitions[2].Width.Value);
        Assert.InRange(f.Left.Bounds.Width / f.Right.Bounds.Width, 0.64, 0.69);
    }
    [AvaloniaFact]
    public async Task ChangingGrammarAndThemeDoesNotModifyTextOrUndo()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("component.axaml", "<TextBlock Text=\"{Binding Path=Name}\" />"));
        var buffer = f.Workspace.Buffer!; var original = buffer.Document.Text;
        Assert.Equal("XAML", f.Left.FindControl<TextBlock>("LanguageStatus")!.Text);
        Assert.IsType<XamlMarkupColorizer>(f.Left.Editor.TextArea.TextView.LineTransformers.Last());
        f.Window.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Dark; f.Pump(); f.Window.RequestedThemeVariant = Avalonia.Styling.ThemeVariant.Light; f.Pump();
        Assert.False(buffer.IsModified); Assert.Equal(original, buffer.Document.Text);
        buffer.Relocate(Path.Combine(f.Root, "plain.txt")); Assert.Null(f.Left.GrammarScope);
        buffer.Relocate(Path.Combine(f.Root, "web.tsx")); Assert.Equal("source.tsx", f.Left.GrammarScope); Assert.False(buffer.IsModified);
    }
}
