using Avalonia.Headless;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
namespace Noteix.Core.Tests;

public sealed class FolderWorkspaceTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-project-tests-" + Guid.NewGuid());
        public string First => Path.Combine(Root, "first.txt");
        public string Second => Path.Combine(Root, "second.css");
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public Fixture()
        {
            Directory.CreateDirectory(Root); File.WriteAllText(First, "original"); File.WriteAllText(Second, "body {}\n");
            Window = new MainWindow(new SettingsStore(Path.Combine(Root, "settings.json"))) { DataContext = VM }; Window.Show();
        }
        public void Dispose()
        {
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace);
            Window.Close();
            if (!Path.GetFullPath(Root).StartsWith(Path.GetFullPath(Path.GetTempPath()), StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException();
            Directory.Delete(Root, true);
        }
    }
    [AvaloniaFact]
    public async Task FolderReplacesHomeAndShowsSidebar()
    {
        using var f = new Fixture(); await f.Window.OpenFolderPathAsync(f.Root); f.Window.UpdateLayout();
        Assert.Single(f.VM.Workspaces); Assert.True(f.VM.SelectedWorkspace!.IsFolder); Assert.False(f.VM.SelectedWorkspace.IsHome);
        Assert.True(f.Window.FindControl<Border>("ProjectSidebar")!.IsVisible); Assert.True(f.VM.SelectedWorkspace.ShowEmptyFolder);
        Assert.False(f.Window.FindControl<DocumentPane>("DocumentView")!.IsEnabled);
    }
    [AvaloniaFact]
    public async Task SwitchingProjectFilesRetainsDirtyBufferAndUndo()
    {
        using var f = new Fixture(); await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(f.First);
        var workspace = f.VM.SelectedWorkspace!; var first = workspace.Buffer!; first.Document.Insert(0, "changed ");
        await f.Window.OpenPathAsync(f.Second); Assert.Single(f.VM.Workspaces); Assert.Equal(2, workspace.AllBuffers.Count());
        Assert.Contains("•", workspace.Entries.Single(n => n.Path == f.First).Label);
        workspace.NavigateHistory(-1); Assert.Same(first, workspace.Buffer); Assert.True(first.IsModified);
        first.Document.UndoStack.Undo(); Assert.False(first.IsModified);
        workspace.NavigateHistory(1); Assert.Equal(f.Second, workspace.Buffer!.Path);
    }
    [AvaloniaFact]
    public async Task ClosingActiveFolderTabProtectsDirtyBuffer()
    {
        using var f = new Fixture(); await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(f.First);
        var workspace = f.VM.SelectedWorkspace!; workspace.Buffer!.Document.Text = "hidden dirty";
        await f.Window.OpenPathAsync(f.Second);
        // First Ctrl+W closes the clean active tab and activates the dirty one.
        f.Window.KeyPressQwerty(Avalonia.Input.PhysicalKey.W, Avalonia.Input.RawInputModifiers.Control);
        f.Window.KeyReleaseQwerty(Avalonia.Input.PhysicalKey.W, Avalonia.Input.RawInputModifiers.Control);
        await Task.Delay(20);
        Assert.Empty(f.Window.OwnedWindows); Assert.Equal(f.First, workspace.Buffer!.Path); Assert.Single(workspace.OpenTabs);
        // Second Ctrl+W asks before discarding the dirty buffer.
        f.Window.KeyPressQwerty(Avalonia.Input.PhysicalKey.W, Avalonia.Input.RawInputModifiers.Control);
        f.Window.KeyReleaseQwerty(Avalonia.Input.PhysicalKey.W, Avalonia.Input.RawInputModifiers.Control);
        var dialog = Assert.Single(f.Window.OwnedWindows);
        dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Anuluj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(20); Assert.Same(workspace, f.VM.SelectedWorkspace); Assert.Contains(workspace.AllBuffers, b => b.IsModified);
    }
    [AvaloniaFact]
    public async Task SharedBufferSurvivesClosingOneOwner()
    {
        using var f = new Fixture(); await f.Window.OpenPathAsync(f.First); var standalone = f.VM.SelectedWorkspace!; var buffer = standalone.Buffer!;
        await f.Window.OpenFolderPathAsync(f.Root); var folder = f.VM.SelectedWorkspace!; await f.Window.OpenPathAsync(f.First);
        Assert.Same(buffer, folder.Buffer); buffer.Document.Text = "shared";
        f.VM.CloseWorkspaceCommand.Execute(standalone); Assert.Same(buffer, f.VM.Documents.Find(f.First)); Assert.Equal("shared", folder.Buffer!.Document.Text);
    }
    [AvaloniaFact]
    public async Task LazyExpansionAndFilteringWork()
    {
        using var f = new Fixture(); var sub = FolderFiles.Create(f.Root, f.Root, "nested", true); FolderFiles.Create(f.Root, sub, "target.json", false);
        await f.Window.OpenFolderPathAsync(f.Root); var workspace = f.VM.SelectedWorkspace!;
        var directory = workspace.Entries.Single(n => n.IsDirectory && n.Name == "nested");
        Assert.True(Assert.Single(directory.Children).IsPlaceholder); await directory.EnsureChildrenAsync(); Assert.Equal("target.json", Assert.Single(directory.Children).Name);
        workspace.FilterText = "target"; await workspace.RefreshAsync(); Assert.Single(workspace.Entries); Assert.Contains("nested", workspace.Entries[0].Name);
        workspace.FilterText = "nothing"; workspace.FilterText = "first"; await workspace.RefreshAsync(); Assert.Equal("first.txt", Assert.Single(workspace.Entries).Name);
    }
    [AvaloniaFact]
    public async Task RecentsAreDeduplicatedAndPersisted()
    {
        using var f = new Fixture(); await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(f.First); await f.Window.OpenPathAsync(f.First);
        Assert.Single(f.VM.RecentFiles); Assert.Single(f.VM.RecentFolders);
        var settings = new SettingsStore(Path.Combine(f.Root, "settings.json")).Load(); Assert.Single(settings.RecentFiles); Assert.Single(settings.RecentFolders); Assert.Equal(f.First, settings.RecentFiles[0]);
    }
    [AvaloniaFact]
    public async Task HiddenDirtyBufferBlocksApplicationExit()
    {
        using var f = new Fixture(); await f.Window.OpenFolderPathAsync(f.Root); await f.Window.OpenPathAsync(f.First); f.VM.SelectedWorkspace!.Buffer!.Document.Text = "keep"; await f.Window.OpenPathAsync(f.Second);
        f.Window.Close(); Assert.True(f.Window.IsVisible); var dialog = Assert.Single(f.Window.OwnedWindows); dialog.Close(); await Task.Delay(20); Assert.True(f.Window.IsVisible);
    }
}
