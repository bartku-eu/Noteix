using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<HomeWorkspaceViewModel> Workspaces { get; } = [new()];
    public ObservableCollection<HomeWorkspaceViewModel> LooseWorkspaces { get; } = [];
    public ObservableCollection<RecentPath> RecentFiles { get; } = [];
    public ObservableCollection<RecentPath> RecentFolders { get; } = [];
    public ObservableCollection<FavoriteEntry> Favorites { get; } = [];
    [ObservableProperty] private bool showRecentFilesOnHome = true;
    [ObservableProperty] private bool showRecentFoldersOnHome = true;
    [ObservableProperty] private bool showFavoritesOnHome = true;
    public bool ShowRecentColumns => ShowRecentFilesOnHome || ShowRecentFoldersOnHome;
    partial void OnShowRecentFilesOnHomeChanged(bool value) => OnPropertyChanged(nameof(ShowRecentColumns));
    partial void OnShowRecentFoldersOnHomeChanged(bool value) => OnPropertyChanged(nameof(ShowRecentColumns));
    [ObservableProperty] private HomeWorkspaceViewModel? selectedWorkspace;
    public DocumentRegistry Documents { get; } = new();
    [ObservableProperty] private string notificationText = "";
    public bool HasNotification => !string.IsNullOrWhiteSpace(NotificationText);
    partial void OnNotificationTextChanged(string value) => OnPropertyChanged(nameof(HasNotification));
    public bool NoRecentFiles => RecentFiles.Count == 0;
    public bool NoRecentFolders => RecentFolders.Count == 0;
    public bool NoFavorites => Favorites.Count == 0;
    public MainWindowViewModel()
    {
        SelectedWorkspace = Workspaces[0];
        LooseWorkspaces.Add(Workspaces[0]);
        RecentFiles.CollectionChanged += (_, _) => OnPropertyChanged(nameof(NoRecentFiles));
        RecentFolders.CollectionChanged += (_, _) => OnPropertyChanged(nameof(NoRecentFolders));
        Favorites.CollectionChanged += (_, _) => OnPropertyChanged(nameof(NoFavorites));
    }
    [RelayCommand] private void AddWorkspace() { var workspace = new HomeWorkspaceViewModel(); Workspaces.Add(workspace); LooseWorkspaces.Add(workspace); SelectedWorkspace = workspace; }
    public void SwitchToLoose() { if (LooseWorkspaces.LastOrDefault() is { } loose) SelectedWorkspace = loose; else AddWorkspace(); }
    public void OpenDocument(DocumentBuffer buffer)
    {
        if (SelectedWorkspace is { } current && (current.IsFolder || current.IsSplit)) { SelectedWorkspace.Navigate(buffer); return; }
        if (Workspaces.FirstOrDefault(w => !w.IsFolder && w.Buffer == buffer) is { } existing) { SelectedWorkspace = existing; return; }
        if (SelectedWorkspace?.IsHome != true) AddWorkspace();
        SelectedWorkspace!.Navigate(buffer);
    }
    public async Task OpenFolderAsync(string path)
    {
        path = System.IO.Path.GetFullPath(path);
        if (Workspaces.FirstOrDefault(w => w.FolderPath is { } root && FolderFiles.SamePath(root, path)) is { } existing) { SelectedWorkspace = existing; return; }
        if (!Directory.Exists(path)) throw new DirectoryNotFoundException(path);
        FolderFiles.ValidatePath(path, path);
        var workspace = SelectedWorkspace?.IsHome == true ? SelectedWorkspace : new HomeWorkspaceViewModel();
        await workspace.InitializeFolderAsync(path, Documents);
        LooseWorkspaces.Remove(workspace);
        if (!Workspaces.Contains(workspace)) Workspaces.Add(workspace);
        SelectedWorkspace = workspace;
    }
    public bool IsShared(DocumentBuffer buffer, HomeWorkspaceViewModel except) => Workspaces.Any(w => w != except && w.AllBuffers.Contains(buffer));
    public IEnumerable<DocumentBuffer> AllBuffers => Workspaces.SelectMany(w => w.AllBuffers).Distinct();
    [RelayCommand]
    private void CloseWorkspace(HomeWorkspaceViewModel? workspace)
    {
        if (workspace is null) return;
        var index = Workspaces.IndexOf(workspace); if (index < 0) return;
        var buffers = workspace.AllBuffers.ToArray(); var wasSelected = SelectedWorkspace == workspace;
        Workspaces.RemoveAt(index); LooseWorkspaces.Remove(workspace); workspace.Dispose();
        foreach (var buffer in buffers) if (!AllBuffers.Contains(buffer)) Documents.Release(buffer);
        if (Workspaces.Count == 0) AddWorkspace();
        else if (wasSelected) SelectedWorkspace = Workspaces[Math.Min(index, Workspaces.Count - 1)];
    }
}
public sealed record RecentPath(string Path, bool IsFavorite = false)
{
    public string Name => System.IO.Path.GetFileName(Path.TrimEnd(System.IO.Path.DirectorySeparatorChar)) is { Length: > 0 } name ? name : Path;
}
public sealed record FavoriteEntry(string Path, bool IsFolder)
{
    public string Name => System.IO.Path.GetFileName(Path.TrimEnd(System.IO.Path.DirectorySeparatorChar)) is { Length: > 0 } name ? name : Path;
    public bool IsFile => !IsFolder;
}
public partial class HomeWorkspaceViewModel : ObservableObject, IDisposable
{
    public EditorPanel LeftPanel { get; } = new();
    public EditorPanel RightPanel { get; } = new();
    public ObservableCollection<DocumentBuffer> OpenTabs { get; } = [];
    public EditorPanel ActivePanel => RightActive ? RightPanel : LeftPanel;
    [ObservableProperty] private bool isSplit;
    [ObservableProperty] private SplitOrientation splitOrientation = SplitOrientation.Vertical;
    [ObservableProperty] private bool rightActive;
    [ObservableProperty] private bool synchronizeScrolling;
    [ObservableProperty] private bool comparisonEnabled;
    [ObservableProperty] private string comparisonMessage = "";
    public Avalonia.Controls.GridLength LeftSize { get; set; } = new(1, Avalonia.Controls.GridUnitType.Star);
    private Avalonia.Controls.GridLength rightWidth = new(1, Avalonia.Controls.GridUnitType.Star);
    public Avalonia.Controls.GridLength RightSize
    {
        get => IsSplit ? rightWidth : new(0);
        set { if (IsSplit && value.Value > 0 && !rightWidth.Equals(value)) { rightWidth = value; OnPropertyChanged(); } }
    }
    public DocumentBuffer? Buffer { get => ActivePanel.Buffer; set => ActivePanel.Buffer = value; }
    public DocumentBuffer? ActiveTab
    {
        get => Buffer;
        set { if (value is not null && !ReferenceEquals(value, Buffer)) Navigate(value, false); }
    }
    private bool retainedSplit;
    private readonly HashSet<DocumentBuffer> observed = [];
    private void RebindBuffers()
    {
        foreach (var old in observed.Where(b => !AllBuffers.Contains(b)).ToArray()) { old.PropertyChanged -= BufferChanged; observed.Remove(old); }
        foreach (var document in AllBuffers) if (observed.Add(document)) { document.PropertyChanged -= BufferChanged; document.PropertyChanged += BufferChanged; }
    }
    public HomeWorkspaceViewModel()
    {
        LeftPanel.PropertyChanged += PanelChanged; RightPanel.PropertyChanged += PanelChanged;
    }
    private void PanelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(EditorPanel.Buffer))
        {
            if ((IsFolder || retainedSplit) && ((EditorPanel)sender!).Buffer is { } document) { retained.Add(document); if (!OpenTabs.Contains(document)) OpenTabs.Add(document); }
            RebindBuffers(); OnPropertyChanged(nameof(Buffer)); NotifyView();
        }
        HistoryChanged();
    }
    private void NotifyView()
    {
        OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(IsHome)); OnPropertyChanged(nameof(HasDocument)); OnPropertyChanged(nameof(ActiveTab));
        OnPropertyChanged(nameof(ShowEmptyFolder)); OnPropertyChanged(nameof(ShowDocumentHeader)); UpdateIndicators();
    }
    partial void OnRightActiveChanged(bool value) { OnPropertyChanged(nameof(ActivePanel)); OnPropertyChanged(nameof(Buffer)); NotifyView(); HistoryChanged(); }
    partial void OnIsSplitChanged(bool value) { OnPropertyChanged(nameof(RightSize)); NotifyView(); }
    public void Split()
    {
        retainedSplit = true;
        foreach (var document in AllBuffers.ToArray()) retained.Add(document);
        RebindBuffers(); IsSplit = true;
        if (RightPanel.Buffer is null && LeftPanel.Buffer is { } current) RightPanel.Navigate(current);
    }
    public void ClosePanel(bool right)
    {
        if (!IsSplit) return;
        ComparisonEnabled = false;
        // Buffers remain owned by this workspace until its close guard has handled them.
        if (!right && RightPanel.Buffer is not null) { if (RightPanel.Buffer is { } doc && RightPanel.Position(doc) is { } state) LeftPanel.Restore(doc, state); else LeftPanel.Buffer = RightPanel.Buffer; }
        RightPanel.Buffer = null; RightActive = false; IsSplit = false;
    }
    [ObservableProperty] private string? folderPath;
    [ObservableProperty] private bool sidebarVisible = true;
    [ObservableProperty] private string filterText = "";
    [ObservableProperty] private string? folderMessage;
    [ObservableProperty] private FolderNode? selectedEntry;
    [ObservableProperty] private ObservableCollection<FolderNode> entries = [];
    private DocumentRegistry? registry;
    private readonly HashSet<DocumentBuffer> retained = [];
    private CancellationTokenSource? filterCancellation;
    private int revision;
    public bool IsFolder => FolderPath is not null;
    private Avalonia.Controls.GridLength sidebarWidth = new(220);
    public Avalonia.Controls.GridLength SidebarSize
    {
        get => HasSidebar ? sidebarWidth : new(0);
        set { if (HasSidebar && value.Value > 0) { sidebarWidth = value; OnPropertyChanged(); } }
    }
    public bool ShowDocumentHeader => IsSplit && HasDocument;
    public bool HasDocument => Buffer is not null;
    public bool ShowEmptyFolder => IsFolder && Buffer is null;
    public bool IsHome => !IsFolder && !IsSplit && Buffer is null;
    public bool HasSidebar => IsFolder && SidebarVisible;
    public string FolderTitle => FolderPath is null ? "" : new DirectoryInfo(FolderPath).Name;
    public string Title => (IsFolder ? FolderTitle : Buffer?.Title.TrimEnd(' ', '•') ?? (IsSplit ? "Dwa panele" : "Strona startowa")) + (AllBuffers.Any(b => b.IsModified) ? " •" : "");
    public IEnumerable<DocumentBuffer> AllBuffers => retained.Concat(new[] { LeftPanel.Buffer, RightPanel.Buffer }.OfType<DocumentBuffer>()).Distinct();
    public void Retain(DocumentBuffer document) { retained.Add(document); if ((IsFolder || retainedSplit) && !OpenTabs.Contains(document)) OpenTabs.Add(document); RebindBuffers(); OnPropertyChanged(nameof(Title)); }
    public bool CanBack => ActivePanel.CanBack;
    public bool CanForward => ActivePanel.CanForward;
    public async Task InitializeFolderAsync(string path, DocumentRegistry documents)
    {
        registry = documents; FolderPath = path; await RefreshAsync();
    }
    partial void OnFolderPathChanged(string? value) { OnPropertyChanged(nameof(IsFolder)); OnPropertyChanged(nameof(IsHome)); OnPropertyChanged(nameof(HasSidebar)); OnPropertyChanged(nameof(SidebarSize)); OnPropertyChanged(nameof(ShowEmptyFolder)); OnPropertyChanged(nameof(ShowDocumentHeader)); OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(FolderTitle)); }
    partial void OnSidebarVisibleChanged(bool value) { OnPropertyChanged(nameof(HasSidebar)); OnPropertyChanged(nameof(SidebarSize)); }
    partial void OnFilterTextChanged(string value) { _ = RefreshAsync(true); }
    public async Task RefreshAsync(bool debounce = false)
    {
        if (FolderPath is null || registry is null) return;
        filterCancellation?.Cancel(); filterCancellation?.Dispose(); filterCancellation = new();
        var token = filterCancellation.Token; var current = ++revision; var query = FilterText; var root = FolderPath;
        try
        {
            if (debounce) await Task.Delay(250, token);
            var listing = await Task.Run(() => string.IsNullOrWhiteSpace(query) ? FolderFiles.List(root, root) : FolderFiles.Search(root, query, token), token);
            if (token.IsCancellationRequested || current != revision) return;
            Entries = new(listing.Entries.Select(entry => new FolderNode(root, entry, registry)));
            UpdateIndicators();
            FolderMessage = listing.Truncated ? "Ograniczono wyniki do 500 plików lub 20000 folderów. Doprecyzuj nazwę." : listing.Errors.Count > 0 ? "Nie można odczytać części folderów: " + listing.Errors[0] : "";
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { if (current == revision) FolderMessage = ex.Message; }
    }
    private void BufferChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(DocumentBuffer.Title) or nameof(DocumentBuffer.Path)) { OnPropertyChanged(nameof(Title)); UpdateIndicators(); } }
    private void UpdateIndicators()
    {
        foreach (var entry in Entries) entry.UpdateIndicators();
        FolderNode? Find(IEnumerable<FolderNode> nodes)
        {
            foreach (var node in nodes)
            {
                if (!node.IsPlaceholder && !node.IsDirectory && Buffer?.Path is { } path && FolderFiles.SamePath(node.Path, path)) return node;
                if (!node.IsPlaceholder && Find(node.Children) is { } child) return child;
            }
            return null;
        }
        SelectedEntry = Find(Entries);
    }
    public void Navigate(DocumentBuffer document, bool record = true) { if (record) ActivePanel.Navigate(document); else Buffer = document; HistoryChanged(); }
    public void NavigateHistory(int direction) => ActivePanel.Move(direction);
    private void HistoryChanged() { OnPropertyChanged(nameof(CanBack)); OnPropertyChanged(nameof(CanForward)); }
    public void Forget(DocumentBuffer document)
    {
        retained.Remove(document); OpenTabs.Remove(document); LeftPanel.Forget(document); RightPanel.Forget(document); observed.Remove(document); document.PropertyChanged -= BufferChanged;
        if (Buffer == document) Buffer = null;
        HistoryChanged(); NotifyView();
    }
    public void Dispose()
    {
        filterCancellation?.Cancel(); filterCancellation?.Dispose(); filterCancellation = null; revision++;
        LeftPanel.PropertyChanged -= PanelChanged; RightPanel.PropertyChanged -= PanelChanged;
        foreach (var document in AllBuffers.ToArray()) document.PropertyChanged -= BufferChanged;
        retained.Clear(); observed.Clear(); LeftPanel.Clear(); RightPanel.Clear();
    }
    public override string ToString() => Title;
}
