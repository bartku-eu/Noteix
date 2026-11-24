using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Editor;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private bool suppressProjectOpen;
    private void LoadRecentPaths()
    {
        if (DataContext is not MainWindowViewModel vm) return;
        vm.RecentFiles.Clear(); foreach (var path in settings.RecentFiles) vm.RecentFiles.Add(new(path));
        vm.RecentFolders.Clear(); foreach (var path in settings.RecentFolders) vm.RecentFolders.Add(new(path));
    }
    private void RememberPath(string path, bool folder)
    {
        path = Path.GetFullPath(path);
        var previous = folder ? settings.RecentFolders : settings.RecentFiles;
        var recent = new[] { path }.Concat(previous.Where(old => !FolderFiles.SamePath(old, path))).Take(10).ToArray();
        settings = folder ? settings with { RecentFolders = recent } : settings with { RecentFiles = recent };
        try { settingsStore.Save(settings); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status.Text = "Nie udało się zapisać historii: " + ex.Message; }
        LoadRecentPaths();
    }
    private async void OpenRecentFile(object? sender, RoutedEventArgs e) { if (sender is Button { Tag: string path }) await FileAction(() => OpenPathAsync(path)); }
    private async void OpenRecentFolder(object? sender, RoutedEventArgs e) { if (sender is Button { Tag: string path }) await FileAction(() => OpenFolderPathAsync(path)); }
    private async void OpenFolder(object? sender, RoutedEventArgs e) => await FileAction(async () =>
    {
        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions { Title = "Otwórz folder", AllowMultiple = false });
        if (folders.Count > 0 && folders[0].TryGetLocalPath() is { } path) await OpenFolderPathAsync(path);
    });
    public async Task OpenFolderPathAsync(string path)
    {
        await ViewModel.OpenFolderAsync(path); RememberPath(path, true);
        Status.Text = "Wybierz plik z listy po lewej";
    }
    private async void ProjectSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (suppressProjectOpen) return;
        if (ProjectTree.SelectedItem is FolderNode { IsDirectory: false, IsPlaceholder: false } node)
            if (ViewModel.SelectedWorkspace?.Buffer?.Path is not { } current || !FolderFiles.SamePath(current, node.Path)) await FileAction(() => OpenPathAsync(node.Path));
    }
    private void NavigateBack(object? sender, RoutedEventArgs e) { if (!ioBusy) ViewModel.SelectedWorkspace?.NavigateHistory(-1); }
    private void NavigateForward(object? sender, RoutedEventArgs e) { if (!ioBusy) ViewModel.SelectedWorkspace?.NavigateHistory(1); }
    private async void RefreshProject(object? sender, RoutedEventArgs e) { if (ViewModel.SelectedWorkspace is { } workspace) await workspace.RefreshAsync(); }
    private async Task RefreshFolderViewsAsync()
    {
        foreach (var workspace in ViewModel.Workspaces.Where(w => w.IsFolder).ToArray()) await workspace.RefreshAsync();
    }
    private void ProjectContextRequested(object? sender, ContextRequestedEventArgs e)
    {
        if (ViewModel.SelectedWorkspace is not { FolderPath: { } root } workspace) return;
        var container = e.Source as TreeViewItem ?? (e.Source as Control)?.GetVisualAncestors().OfType<TreeViewItem>().FirstOrDefault();
        var node = container?.DataContext as FolderNode;
        var selectedPath = node is { IsPlaceholder: false } ? node.Path : root;
        var isDirectory = node?.IsDirectory ?? true;
        var parent = isDirectory ? selectedPath : Path.GetDirectoryName(selectedPath)!;
        var menu = new ContextMenu();
        void Add(string name, Func<Task> action) { var item = new MenuItem { Header = name }; item.Click += async (_, _) => await FileAction(action); menu.Items.Add(item); }
        if (!isDirectory)
        {
            Add("Otwórz", () => OpenPathAsync(selectedPath));
            Add("Otwórz w drugim panelu", async () =>
            {
                var other = !workspace.RightActive; workspace.Split(); ViewModel.SelectedWorkspace = workspace; workspace.RightActive = other;
                await OpenPathAsync(selectedPath);
            });
            Add("Zmień nazwę…", async () =>
            {
                var name = await AskNameAsync("Zmień nazwę pliku", Path.GetFileName(selectedPath)); if (name is null) return;
                var destination = FolderFiles.ChildPath(root, parent, name);
                if (ViewModel.Documents.Find(destination) is { } existing && existing != ViewModel.Documents.Find(selectedPath)) throw new IOException("Docelowy plik jest już otwarty.");
                var renamed = FolderFiles.RenameFile(root, selectedPath, name);
                if (ViewModel.Documents.Find(selectedPath) is { } buffer) { ViewModel.Documents.RegisterSave(buffer, renamed); buffer.Relocate(renamed); }
                RememberPath(renamed, false); await RefreshFolderViewsAsync();
            });
        }
        Add("Nowy plik…", () => CreateProjectEntryAsync(workspace, parent, false));
        Add("Nowy folder…", () => CreateProjectEntryAsync(workspace, parent, true));
        Add("Odśwież", () => workspace.RefreshAsync());
        Add("Kopiuj ścieżkę", async () => { if (Clipboard is { } clipboard) await clipboard.SetTextAsync(selectedPath); });
        Add("Pokaż w Eksploratorze", async () =>
        {
            if (OperatingSystem.IsWindows()) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + selectedPath + "\"") { UseShellExecute = true });
            else if (await StorageProvider.TryGetFolderFromPathAsync(parent) is { } folder) await Launcher.LaunchUriAsync(folder.Path);
        });
        if (node is not null && !FolderFiles.SamePath(selectedPath, root)) Add("Usuń do Kosza…", () => DeleteProjectEntryAsync(root, selectedPath, isDirectory));
        Add("Właściwości", async () =>
        {
            var info = new FileInfo(selectedPath);
            await ChooseAsync("Właściwości", selectedPath + (isDirectory ? "\nFolder" : $"\nRozmiar: {info.Length:N0} bajtów\nModyfikacja: {info.LastWriteTime:g}"), "Zamknij");
        });
        menu.Placement = PlacementMode.Pointer;
        menu.Open(ProjectTree); e.Handled = true;
    }
    private async Task<string?> AskNameAsync(string title, string initial)
    {
        var dialog = CreateDialog(title, 420, 190);
        var name = new TextBox { Text = initial, Watermark = "Nazwa, np. style.css", Margin = new Thickness(0, 0, 0, 14) };
        var create = new Button { Content = "OK", MinWidth = 80 };
        var cancel = new Button { Content = "Anuluj", Margin = new Thickness(8, 0, 0, 0) };
        create.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(name.Text)) dialog.Close(name.Text); };
        cancel.Click += (_, _) => dialog.Close();
        SetDialogBody(dialog, new StackPanel { Margin = new Thickness(20), Children = { name, new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Children = { create, cancel } } } });
        dialog.Opened += (_, _) => { name.Focus(); name.SelectAll(); };
        dialog.KeyDown += (_, key) => { if (key.Key == Key.Escape) dialog.Close(); };
        return await dialog.ShowDialog<string?>(this);
    }
    private async Task CreateProjectEntryAsync(HomeWorkspaceViewModel workspace, string parent, bool directory)
    {
        if (workspace.FolderPath is not { } root) return;
        var name = await AskNameAsync(directory ? "Nowy folder" : "Nowy plik", directory ? "Nowy folder" : "Nowy plik.txt");
        if (name is null) return;
        var path = FolderFiles.Create(root, parent, name, directory);
        await RefreshFolderViewsAsync();
        if (!directory) { ViewModel.SelectedWorkspace = workspace; await OpenPathAsync(path); }
    }
    private async Task DeleteProjectEntryAsync(string root, string path, bool directory)
    {
        FolderFiles.ValidatePath(root, path);
        if (directory && Directory.EnumerateFileSystemEntries(path).Any()) throw new IOException("Można usuwać tylko puste foldery. Noteix nie usuwa rekurencyjnie ich zawartości.");
        if (!OperatingSystem.IsWindows()) throw new PlatformNotSupportedException("Usuwanie do Kosza jest obecnie dostępne tylko w Windows.");
        var buffer = ViewModel.Documents.Find(path);
        if (buffer?.IsModified == true && !await ProtectAsync(buffer)) return;
        if (await ChooseAsync("Usuń do Kosza", $"Przenieść „{Path.GetFileName(path)}” do Kosza? Bufor tego pliku zostanie zamknięty we wszystkich przestrzeniach.", "Usuń", "Anuluj") != 0) return;
        // Revalidate after the modal: nothing recursive, and no silent loss of the editor buffer on failure.
        FolderFiles.ValidatePath(root, path);
        if (directory && Directory.EnumerateFileSystemEntries(path).Any()) throw new IOException("Folder przestał być pusty.");
        if (directory) Microsoft.VisualBasic.FileIO.FileSystem.DeleteDirectory(path, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
        else Microsoft.VisualBasic.FileIO.FileSystem.DeleteFile(path, Microsoft.VisualBasic.FileIO.UIOption.OnlyErrorDialogs, Microsoft.VisualBasic.FileIO.RecycleOption.SendToRecycleBin);
        if (buffer is not null)
        {
            foreach (var owner in ViewModel.Workspaces.Where(w => w.AllBuffers.Contains(buffer)).ToArray()) owner.Forget(buffer);
            ViewModel.Documents.Release(buffer);
        }
        await RefreshFolderViewsAsync();
    }
}
