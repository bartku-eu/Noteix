using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.Views;
using Noteix.Desktop.ViewModels;
using Noteix.Editor;
namespace Noteix.Core.Tests;

public sealed class StageSixTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-six-" + Guid.NewGuid());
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
        public string File(string name, string text) { var path = Path.Combine(Root, name); System.IO.File.WriteAllText(path, text); return path; }
        public void Pump() { Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public void Dispose()
        {
            foreach (var dialog in Window.OwnedWindows.ToArray()) dialog.Close();
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace); Window.Close();
            Directory.Delete(Root, true);
        }
    }
    [AvaloniaFact] public async Task NormalRestartRestoresFolderSplitSharedBufferAndCarets()
    {
        using var f = new Fixture(); var path = f.File("long.cs", string.Join("\n", Enumerable.Range(0, 300).Select(i => "// " + i)));
        await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(path); f.VM.SelectedWorkspace!.Split(); f.Pump();
        f.Left.Editor.CaretOffset = 12; f.Right.Editor.CaretOffset = 32; f.Left.ScrollToOffsets(0, 300); f.Right.ScrollToOffsets(0, 600); f.Pump(); f.Window.Close();
        var vm = new MainWindowViewModel(); var window = new MainWindow(f.Store) { DataContext = vm }; window.Show();
        try
        {
            await window.StartupWork; window.UpdateLayout(); Dispatcher.UIThread.RunJobs();
            var workspace = vm.SelectedWorkspace!; Assert.Single(vm.Workspaces); Assert.True(workspace.IsFolder); Assert.True(workspace.IsSplit);
            var left = window.FindControl<DocumentPane>("DocumentView")!; var right = window.FindControl<DocumentPane>("RightDocumentView")!;
            Assert.Same(left.Buffer, right.Buffer); Assert.Equal(12, left.Editor.CaretOffset); Assert.Equal(32, right.Editor.CaretOffset); Assert.True(left.Editor.VerticalOffset > 0); Assert.True(right.Editor.VerticalOffset > left.Editor.VerticalOffset);
        }
        finally { foreach (var workspace in vm.Workspaces.ToArray()) vm.CloseWorkspaceCommand.Execute(workspace); window.Close(); }
    }
    [AvaloniaTheory][InlineData(false)][InlineData(true)]
    public async Task SessionRestoresExplicitUtf16WithoutBom(bool dirty)
    {
        using var f = new Fixture(); var path = Path.Combine(f.Root, "utf16.txt"); var bytes = new System.Text.UnicodeEncoding(false, false, true).GetBytes("Zażółć UTF16"); await System.IO.File.WriteAllBytesAsync(path, bytes);
        var buffer = f.VM.Documents.Open(new(path, TextCodec.Decode(bytes, TextEncoding.Utf16LE), TextFileStore.Fingerprint(bytes))); f.VM.OpenDocument(buffer);
        if (dirty) buffer.Document.Insert(0, "edit "); await f.Window.CheckpointAsync(); var state = SessionStore.Read(f.Window.CurrentSessionPath!)!;
        using var target = new Fixture(); await target.Window.RestoreSessionAsync(state); var restored = target.VM.AllBuffers.Single();
        Assert.Equal(dirty ? "edit Zażółć UTF16" : "Zażółć UTF16", restored.Document.Text); Assert.Equal(TextEncoding.Utf16LE, restored.Encoding); Assert.Equal(dirty, restored.IsModified); Assert.Null(restored.ExternalMessage);
    }
    [AvaloniaFact] public async Task CheckpointPreservesHiddenAndUntitledDirtyBuffers()
    {
        using var f = new Fixture(); var path = f.File("named.txt", "saved"); await f.Window.OpenPathAsync(path); var named = f.VM.SelectedWorkspace!.Buffer!; named.Document.Text = "dirty named";
        f.VM.SelectedWorkspace.Split(); f.VM.SelectedWorkspace.RightActive = true; var untitled = new DocumentBuffer(); untitled.Document.Text = "Zażółć recovery"; f.VM.OpenDocument(untitled);
        f.VM.SelectedWorkspace.ClosePanel(true); Assert.True(await f.Window.CheckpointAsync());
        var snapshot = SessionStore.Read(f.Window.CurrentSessionPath!)!; Assert.Equal(2, snapshot.Documents.Length); Assert.Contains(snapshot.Documents, d => d.Text == "Zażółć recovery"); Assert.Contains(snapshot.Documents, d => d.Text == "dirty named");
        using var target = new Fixture(); await target.Window.RestoreSessionAsync(snapshot);
        Assert.Contains(target.VM.AllBuffers, b => b.Path is null && b.Document.Text == "Zażółć recovery" && b.IsModified); Assert.Contains(target.VM.AllBuffers, b => b.Path == path && b.IsModified);
        Assert.Equal("saved", await System.IO.File.ReadAllTextAsync(path));
    }
    [AvaloniaFact] public async Task StartupOffersRecoveryAndArchivesOnlyAfterCheckpoint()
    {
        using var f = new Fixture(); var id = Guid.NewGuid().ToString("N");
        var doc = new SessionDocument(id, null, "crash text", "", TextEncoding.Utf8, TextEncoding.Utf8, null, false);
        var panel = new SessionPanel(id, [], [id], 0); var empty = new SessionPanel(null, [], [], -1);
        var state = new SessionState(1, DateTimeOffset.UtcNow, false, 0, [doc], [new(null, [id], panel, empty, false, false, false, false, true, 220, 1, 1)]);
        var isolated = Path.Combine(f.Root, "recovery"); var store = new SettingsStore(Path.Combine(isolated, "settings.json"));
        using (var checkpoint = new SessionStore(Path.Combine(isolated, "sessions"))) await checkpoint.SaveAsync(state);
        var vm = new MainWindowViewModel(); var window = new MainWindow(store) { DataContext = vm }; window.Show();
        try
        {
            var dialog = Assert.Single(window.OwnedWindows); Assert.Equal("Odzyskiwanie dokumentów", dialog.Title);
            dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Przywróć").RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); await window.StartupWork;
            Assert.Equal("crash text", vm.SelectedWorkspace!.Buffer!.Document.Text); Assert.True(vm.SelectedWorkspace.Buffer.IsModified);
            Assert.Single(Directory.GetFiles(Path.Combine(isolated, "sessions", "archive"), "*.json"));
        }
        finally { foreach (var workspace in vm.Workspaces.ToArray()) vm.CloseWorkspaceCommand.Execute(workspace); window.Close(); }
    }
    [AvaloniaFact] public async Task ExternalCleanReloadPreservesIndependentViewStates()
    {
        using var f = new Fixture(); var path = f.File("file.txt", "original text long enough"); await f.Window.OpenPathAsync(path); f.VM.SelectedWorkspace!.Split(); f.Pump();
        f.Left.Editor.CaretOffset = 2; f.Right.Editor.CaretOffset = 8;
        await System.IO.File.WriteAllTextAsync(path, "external replacement long enough"); await f.Window.RefreshExternalFilesAsync();
        Assert.Equal("external replacement long enough", f.Left.Editor.Text); Assert.Same(f.Left.Editor.Document, f.Right.Editor.Document); Assert.Equal(2, f.Left.Editor.CaretOffset); Assert.Equal(8, f.Right.Editor.CaretOffset); Assert.False(f.Left.Buffer!.IsModified);
    }
    [AvaloniaFact] public async Task DirtyExternalChangeAndDeletionKeepTextAndBlockUnsafeSave()
    {
        using var f = new Fixture(); var path = f.File("file.txt", "disk"); await f.Window.OpenPathAsync(path); var buffer = f.Left.Buffer!; buffer.Document.Text = "my edits";
        await System.IO.File.WriteAllTextAsync(path, "external"); await f.Window.RefreshExternalFilesAsync(); Assert.Equal("my edits", buffer.Document.Text); Assert.NotNull(buffer.ExternalMessage); Assert.True(f.VM.HasNotification);
        f.Window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.S, RawInputModifiers.Control);
        for (var i = 0; i < 100 && !f.Window.OwnedWindows.Any(); i++) await Task.Delay(10);
        var error = Assert.Single(f.Window.OwnedWindows); Assert.Equal("Nie udało się wykonać operacji", error.Title); error.Close(); await Task.Delay(20);
        Assert.Equal("external", await System.IO.File.ReadAllTextAsync(path)); System.IO.File.Delete(path); await f.Window.RefreshExternalFilesAsync(); Assert.Equal("my edits", buffer.Document.Text);
        Assert.True(await f.Window.CheckpointAsync()); Assert.Equal("my edits", Assert.Single(SessionStore.Read(f.Window.CurrentSessionPath!)!.Documents).Text);
    }
    [AvaloniaFact] public async Task CleanDeletedFileStillRequiresCloseDecision()
    {
        using var f = new Fixture(); var path = f.File("file.txt", "only remaining copy"); await f.Window.OpenPathAsync(path); System.IO.File.Delete(path); await f.Window.RefreshExternalFilesAsync();
        f.Window.Close(); Assert.True(f.Window.IsVisible); var dialog = Assert.Single(f.Window.OwnedWindows); dialog.Close(); await Task.Delay(20); Assert.True(f.Window.IsVisible); Assert.Equal("only remaining copy", f.Left.Editor.Text);
    }
    [AvaloniaFact] public async Task RecoveryAgainstChangedDiskAndExistingDirtyBufferKeepsBoth()
    {
        using var f = new Fixture(); var path = f.File("file.txt", "saved"); await f.Window.OpenPathAsync(path); var buffer = f.Left.Buffer!; buffer.Document.Text = "recovery"; await f.Window.CheckpointAsync(); var state = SessionStore.Read(f.Window.CurrentSessionPath!)!;
        buffer.Document.Text = "current edits"; await f.Window.RestoreSessionAsync(state);
        Assert.Contains(f.VM.AllBuffers, b => b.Path == path && b.Document.Text == "current edits"); Assert.Contains(f.VM.AllBuffers, b => b.Path is null && b.Document.Text == "recovery");
    }
    [AvaloniaFact] public async Task MonitoringAndRecoveryCanBeDisabledIndependently()
    {
        using var f = new Fixture(new() { MonitorFiles = false, RecoveryEnabled = false }); var path = f.File("file.txt", "disk"); await f.Window.OpenPathAsync(path); f.Left.Buffer!.Document.Text = "local";
        await System.IO.File.WriteAllTextAsync(path, "external"); await f.Window.RefreshExternalFilesAsync(); Assert.Null(f.Left.Buffer.ExternalMessage);
        await f.Window.CheckpointAsync(); Assert.Null(Assert.Single(SessionStore.Read(f.Window.CurrentSessionPath!)!.Documents).Text);
    }
    [AvaloniaFact] public async Task CancelledCloseDoesNotExcludeEarlierDiscardFromRecovery()
    {
        using var f = new Fixture(); var first = f.File("a.txt", "a"); var second = f.File("b.txt", "b");
        await f.Window.OpenPathAsync(first); var a = f.Left.Buffer!; a.Document.Text = "dirty a"; await f.Window.OpenPathAsync(second); f.Left.Buffer!.Document.Text = "dirty b";
        f.Window.Close(); var dialog = Assert.Single(f.Window.OwnedWindows); dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Nie zapisuj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        for (var i = 0; i < 100 && !f.Window.OwnedWindows.Any(); i++) await Task.Delay(10);
        dialog = Assert.Single(f.Window.OwnedWindows); dialog.Close(); await Task.Delay(20);
        Assert.True(f.Window.IsVisible); await f.Window.CheckpointAsync(); var snapshot = SessionStore.Read(f.Window.CurrentSessionPath!)!;
        Assert.Contains(snapshot.Documents, d => d.Text == "dirty a"); Assert.Contains(snapshot.Documents, d => d.Text == "dirty b");
    }
    [AvaloniaFact] public async Task ExplicitDiscardOnNormalExitDoesNotRestoreOldDirtyText()
    {
        using var f = new Fixture(); var path = f.File("a.txt", "saved"); await f.Window.OpenPathAsync(path); f.Left.Buffer!.Document.Text = "discarded edits"; await f.Window.CheckpointAsync();
        f.Window.Close(); var dialog = Assert.Single(f.Window.OwnedWindows); dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Nie zapisuj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(30); Assert.False(f.Window.IsVisible); var snapshot = SessionStore.Read(f.Window.CurrentSessionPath!)!; Assert.True(snapshot.CleanExit); Assert.Null(Assert.Single(snapshot.Documents).Text); Assert.Equal("saved", await System.IO.File.ReadAllTextAsync(path));
    }
    [AvaloniaFact] public async Task ScrollbarsAppearForWheelAndNearEdgeWithoutChangingLayout()
    {
        using var f = new Fixture(); var path = f.File("long.txt", string.Join("\n", Enumerable.Repeat(new string('x', 500), 300))); await f.Window.OpenPathAsync(path); f.Pump();
        var bar = f.Left.Editor.GetVisualDescendants().OfType<ScrollBar>().Single(b => b.Orientation == Avalonia.Layout.Orientation.Vertical); var width = f.Left.Editor.Bounds.Width;
        Assert.Equal(0, bar.Opacity); var point = f.Left.TranslatePoint(new Point(80, 80), f.Window)!.Value; f.Window.MouseWheel(point, new Vector(0, -1)); await Task.Delay(240); f.Pump(); Assert.Equal(1, bar.Opacity);
        f.Window.MouseMove(new Point(5, 5)); await Task.Delay(1550); f.Pump(); Assert.Equal(0, bar.Opacity);
        point = f.Left.TranslatePoint(new Point(f.Left.Bounds.Width - 5, 100), f.Window)!.Value; f.Window.MouseMove(point); await Task.Delay(240); f.Pump(); Assert.Equal(1, bar.Opacity); Assert.Equal(width, f.Left.Editor.Bounds.Width);
    }
    [AvaloniaFact] public void SettingsHaveCustomChromeAndPreferencesAreOutOfHamburger()
    {
        using var f = new Fixture(); UiMenu.Invoke(f.Window, "Ustawienia…"); var dialog = Assert.IsType<SettingsWindow>(Assert.Single(f.Window.OwnedWindows)); Assert.Equal(Avalonia.Platform.ExtendClientAreaChromeHints.NoChrome, dialog.ExtendClientAreaChromeHints);
        var sections = dialog.GetVisualDescendants().OfType<TabControl>().Single(); sections.SelectedIndex = 1; f.Pump();
        var wrap = dialog.GetVisualDescendants().OfType<CheckBox>().Single(b => b.Name == "WrapChoice"); wrap.IsChecked = true; Assert.True(f.Left.Editor.WordWrap); Assert.True(f.Store.Load().WordWrap); dialog.Close();
        f.VM.OpenDocument(new DocumentBuffer()); f.Window.FindControl<Button>("AppMenuButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }
    [AvaloniaTheory][InlineData(340, 280)][InlineData(480, 360)][InlineData(640, 400)][InlineData(900, 700)]
    public void SettingsChromeStaysInsideSmallLogicalViewports(int width, int height)
    {
        using var f = new Fixture(); UiMenu.Invoke(f.Window, "Ustawienia…");
        var dialog = Assert.IsType<SettingsWindow>(Assert.Single(f.Window.OwnedWindows)); dialog.Width = width; dialog.Height = height; dialog.UpdateLayout(); Dispatcher.UIThread.RunJobs(); dialog.UpdateLayout();
        var close = dialog.FindControl<Button>("SettingsCloseButton")!; var point = close.TranslatePoint(default, dialog)!.Value;
        Assert.True(point.X >= 0 && point.X + close.Bounds.Width <= dialog.ClientSize.Width + 1); Assert.True(point.Y >= 0 && point.Y + close.Bounds.Height <= dialog.ClientSize.Height + 1);
        var tabs = dialog.GetVisualDescendants().OfType<TabControl>().Single(); tabs.SelectedIndex = 2; dialog.UpdateLayout(); Assert.Contains(dialog.GetVisualDescendants().OfType<ScrollViewer>(), v => v.Viewport.Height > 0);
        dialog.Close();
    }
    [AvaloniaFact] public async Task NavigationIconsAndFooterAreCentered()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.File("file.cs", "class A {}")); f.Window.Width = 1280; f.Pump();
        var undo = f.Window.FindControl<Button>("TopUndoButton")!; var path = Assert.IsType<Avalonia.Controls.Shapes.Path>(undo.Content); Assert.True(path.Width >= 11); Assert.NotNull(path.Stroke); Assert.True(path.StrokeThickness >= 1.5);
        var language = f.Left.FindControl<TextBlock>("LanguageStatus")!; var encoding = f.Left.FindControl<Button>("EncodingButton")!;
        var a = language.TranslatePoint(new Point(0, language.Bounds.Height / 2), f.Window)!.Value.Y; var b = encoding.TranslatePoint(new Point(0, encoding.Bounds.Height / 2), f.Window)!.Value.Y;
        Assert.InRange(Math.Abs(a - b), 0, 1);
        foreach (var button in f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("topbar") && b.IsEffectivelyVisible))
        {
            var icon = button.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>().OrderByDescending(p => p.Width).First();
            var gb = icon.RenderedGeometry?.Bounds ?? icon.Data!.Bounds;
            var top = icon.TranslatePoint(new Point(gb.X, gb.Y), button)!.Value.Y;
            var bottom = icon.TranslatePoint(new Point(gb.X + gb.Width, gb.Y + gb.Height), button)!.Value.Y;
            Assert.InRange(Math.Abs((top + bottom) / 2 - button.Bounds.Height / 2), 0, 1);
        }
    }
}
