using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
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
    private bool IsFavoritePath(string path, bool folder)
    {
        var list = folder ? settings.FavoriteFolders : settings.FavoriteFiles;
        return list.Any(old => FolderFiles.SamePath(old, path));
    }
    private void LoadRecentPaths()
    {
        if (DataContext is not MainWindowViewModel vm) return;
        vm.RecentFiles.Clear(); foreach (var path in settings.RecentFiles) vm.RecentFiles.Add(new(path, IsFavoritePath(path, false)));
        vm.RecentFolders.Clear(); foreach (var path in settings.RecentFolders) vm.RecentFolders.Add(new(path, IsFavoritePath(path, true)));
        vm.Favorites.Clear();
        foreach (var path in settings.FavoriteFiles) vm.Favorites.Add(new(path, false));
        foreach (var path in settings.FavoriteFolders) vm.Favorites.Add(new(path, true));
        vm.ShowRecentFilesOnHome = settings.ShowRecentFilesOnHome;
        vm.ShowRecentFoldersOnHome = settings.ShowRecentFoldersOnHome;
        vm.ShowFavoritesOnHome = settings.ShowFavoritesOnHome;
    }
    private void ToggleFavoritePath(string path, bool folder)
    {
        path = Path.GetFullPath(path);
        var current = folder ? settings.FavoriteFolders : settings.FavoriteFiles;
        var exists = current.Any(old => FolderFiles.SamePath(old, path));
        var updated = exists
            ? current.Where(old => !FolderFiles.SamePath(old, path)).ToArray()
            : new[] { path }.Concat(current.Where(old => !FolderFiles.SamePath(old, path))).Take(50).ToArray();
        settings = folder ? settings with { FavoriteFolders = updated } : settings with { FavoriteFiles = updated };
        try { settingsStore.Save(settings); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status.Text = "Nie udało się zapisać ulubionych: " + ex.Message; }
        LoadRecentPaths();
    }
    private void RenameFavoritePath(string oldPath, string newPath, bool folder)
    {
        var current = folder ? settings.FavoriteFolders : settings.FavoriteFiles;
        if (!current.Any(old => FolderFiles.SamePath(old, oldPath))) return;
        var updated = current.Select(old => FolderFiles.SamePath(old, oldPath) ? newPath : old).ToArray();
        settings = folder ? settings with { FavoriteFolders = updated } : settings with { FavoriteFiles = updated };
        try { settingsStore.Save(settings); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Status.Text = "Nie udało się zapisać ulubionych: " + ex.Message; }
    }
    private async void OpenFavorite(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: FavoriteEntry favorite }) return;
        await FileAction(async () =>
        {
            if (favorite.IsFolder) await OpenFolderPathAsync(favorite.Path);
            else await OpenPathAsync(favorite.Path);
        });
    }
    private void RemoveFavorite(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: FavoriteEntry favorite }) ToggleFavoritePath(favorite.Path, favorite.IsFolder);
    }
    private void ToggleFavoriteFile(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string path }) ToggleFavoritePath(path, false);
    }
    private void ToggleFavoriteFolder(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string path }) ToggleFavoritePath(path, true);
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
    private void StyleProjectTreeChevrons()
    {
        if (ProjectTree is null) return;
        var compact = new Thickness(7, 0, 2, 0);
        IBrush? chevronBrush = Resources.ThemeDictionaries.TryGetValue(ActualThemeVariant, out var dictionary) && dictionary is ResourceDictionary resources && resources.TryGetResource("WindowFrame", ActualThemeVariant, out var value) ? value as IBrush : null;
        foreach (var item in ProjectTree.GetRealizedContainers().OfType<TreeViewItem>())
        {
            foreach (var panel in item.GetVisualDescendants().OfType<Panel>().Where(p => p.Name == "PART_ExpandCollapseChevronContainer"))
                if (panel.Margin != compact) panel.Margin = compact;
            if (chevronBrush is null) continue;
            foreach (var toggle in item.GetVisualDescendants().OfType<ToggleButton>().Where(t => t.Name == "PART_ExpandCollapseChevron"))
            {
                if (!ReferenceEquals(toggle.Foreground, chevronBrush)) toggle.Foreground = chevronBrush;
                foreach (var path in toggle.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>())
                    if (!ReferenceEquals(path.Fill, chevronBrush)) path.Fill = chevronBrush;
            }
        }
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
        void Add(string name, string glyph, Func<Task> action) { var item = new MenuItem { Header = name, Icon = MenuIcon(glyph) }; item.Click += async (_, _) => await FileAction(action); menu.Items.Add(item); }
        const string fileGlyph = "M 5.2,1.8 L 11.2,1.8 Q 12.2,1.8 12.8,2.5 L 15.7,5.4 Q 16.2,5.9 16.2,6.8 L 16.2,17.8 Q 16.2,19.2 14.8,19.2 L 5.2,19.2 Q 3.8,19.2 3.8,17.8 L 3.8,3.2 Q 3.8,1.8 5.2,1.8 Z M 11.2,2 L 11.2,6.2 Q 11.2,7.4 12.4,7.4 L 16,7.4 M 7,11.5 L 13,11.5 M 7,14.5 L 11.5,14.5";
        const string folderGlyph = "M 3,6 Q 3,4 5,4 L 9,4 Q 10,4 10.7,4.8 L 11.7,6 L 18,6 Q 20.5,6 20.5,8.5 L 20.5,17.5 Q 20.5,20 18,20 L 5,20 Q 3,20 3,17.5 Z M 3.2,9.5 L 20.3,9.5";
        const string starGlyph = "M 7,1 L 8.8,5.1 L 13.4,5.6 L 9.9,8.5 L 11,13 L 7,10.5 L 3,13 L 4.1,8.5 L 0.7,5.6 L 5.2,5.1 Z";
        if (!isDirectory)
        {
            Add("Otwórz", fileGlyph, () => OpenPathAsync(selectedPath));
            Add("Otwórz w drugim panelu", "M 5.5,4 H 18.5 Q 21,4 21,6.5 V 17.5 Q 21,20 18.5,20 H 5.5 Q 3,20 3,17.5 V 6.5 Q 3,4 5.5,4 Z M 12,4.4 V 19.6", async () =>
            {
                var other = !workspace.RightActive; workspace.Split(); ViewModel.SelectedWorkspace = workspace; workspace.RightActive = other;
                await OpenPathAsync(selectedPath);
            });
            Add("Zmień nazwę…", "M 4,16 L 5,12 L 14,3 Q 15,2 16,3 L 17,4 Q 18,5 17,6 L 8,15 Z M 12.5,4.5 L 15.5,7.5", async () =>
            {
                var name = await AskNameAsync("Zmień nazwę pliku", Path.GetFileName(selectedPath)); if (name is null) return;
                var destination = FolderFiles.ChildPath(root, parent, name);
                if (ViewModel.Documents.Find(destination) is { } existing && existing != ViewModel.Documents.Find(selectedPath)) throw new IOException("Docelowy plik jest już otwarty.");
                var renamed = FolderFiles.RenameFile(root, selectedPath, name);
                if (ViewModel.Documents.Find(selectedPath) is { } buffer) { ViewModel.Documents.RegisterSave(buffer, renamed); buffer.Relocate(renamed); }
                RenameFavoritePath(selectedPath, renamed, false);
                RememberPath(renamed, false); await RefreshFolderViewsAsync();
            });
        }
        var favorite = IsFavoritePath(selectedPath, isDirectory);
        Add(favorite ? "Usuń z ulubionych" : "Dodaj do ulubionych", starGlyph, () => { ToggleFavoritePath(selectedPath, isDirectory); return Task.CompletedTask; });
        Add("Nowy plik…", MenuNewFileGlyph, () => CreateProjectEntryAsync(workspace, parent, false));
        Add("Nowy folder…", MenuNewFolderGlyph, () => CreateProjectEntryAsync(workspace, parent, true));
        Add("Odśwież", "M 17.5,9.5 A 7.2,7.2 0 1 0 15.5,15.2 M 17.8,4.5 L 17.8,9.5 L 12.8,9.5", () => workspace.RefreshAsync());
        Add("Kopiuj ścieżkę", "M 7,7 H 15 Q 17,7 17,9 V 17 Q 17,19 15,19 H 7 Q 5,19 5,17 V 9 Q 5,7 7,7 Z M 12,4 H 4 Q 2,4 2,6 V 14", async () => { if (Clipboard is { } clipboard) await clipboard.SetTextAsync(selectedPath); });
        Add("Pokaż w Eksploratorze", folderGlyph, async () =>
        {
            if (OperatingSystem.IsWindows()) System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select,\"" + selectedPath + "\"") { UseShellExecute = true });
            else if (await StorageProvider.TryGetFolderFromPathAsync(parent) is { } folder) await Launcher.LaunchUriAsync(folder.Path);
        });
        if (node is not null && !FolderFiles.SamePath(selectedPath, root)) Add("Usuń do Kosza…", "M 5,6 H 15 M 6.5,6 L 7.5,17 Q 7.6,18 8.5,18 H 11.5 Q 12.4,18 12.5,17 L 13.5,6 M 8,6 V 4 Q 8,3 9,3 H 11 Q 12,3 12,4 V 6 M 9,9 V 15 M 11,9 V 15", () => DeleteProjectEntryAsync(root, selectedPath, isDirectory));
        Add("Właściwości", "M 10,2.2 A 7.8,7.8 0 1 0 10,17.8 A 7.8,7.8 0 1 0 10,2.2 M 10,9 Q 10,11.4 10,13.8 M 10,5.4 Q 10,5.8 10,6.2", async () =>
        {
            var info = new FileInfo(selectedPath);
            await ChooseAsync("Właściwości", selectedPath + (isDirectory ? "\nFolder" : $"\nRozmiar: {info.Length:N0} bajtów\nModyfikacja: {info.LastWriteTime:g}"), "Zamknij");
        });
        menu.Placement = PlacementMode.Pointer;
        menu.Open(ProjectTree); e.Handled = true;
    }
    private async Task<string?> AskNameAsync(string title, string initial)
    {
        var dialog = CreateDialog(title, 420, 112);
        var name = new TextBox { Text = initial, Watermark = "Nazwa, np. style.css", MinHeight = 34, Height = 34, Padding = new Thickness(10, 0), VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center };
        var create = new Button { Content = "OK", Classes = { "primary" }, MinWidth = 88, MinHeight = 34, Height = 34, Padding = new Thickness(14, 0), HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center };
        var cancel = new Button { Content = "Anuluj", MinWidth = 88, MinHeight = 34, Height = 34, Padding = new Thickness(14, 0), HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center, VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center };
        create.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(name.Text)) dialog.Close(name.Text); };
        cancel.Click += (_, _) => dialog.Close();
        var buttons = new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, Spacing = 8, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Children = { create, cancel } };
        var layout = new Grid { RowDefinitions = new RowDefinitions("Auto,Auto"), RowSpacing = 14, Margin = new Thickness(18, 16, 18, 14) };
        layout.Children.Add(name); Grid.SetRow(buttons, 1); layout.Children.Add(buttons);
        SetDialogBody(dialog, layout);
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
