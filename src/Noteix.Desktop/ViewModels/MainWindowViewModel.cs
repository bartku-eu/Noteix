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
    public ObservableCollection<RecentPath> RecentFiles { get; } = [];
    public ObservableCollection<RecentPath> RecentFolders { get; } = [];
    [ObservableProperty] private HomeWorkspaceViewModel? selectedWorkspace;
    public DocumentRegistry Documents { get; } = new();
    public bool NoRecentFiles => RecentFiles.Count == 0;
    public bool NoRecentFolders => RecentFolders.Count == 0;
    public MainWindowViewModel()
    {
        SelectedWorkspace = Workspaces[0];
        RecentFiles.CollectionChanged += (_, _) => OnPropertyChanged(nameof(NoRecentFiles));
        RecentFolders.CollectionChanged += (_, _) => OnPropertyChanged(nameof(NoRecentFolders));
    }
    [RelayCommand] private void AddWorkspace() { var workspace = new HomeWorkspaceViewModel(); Workspaces.Add(workspace); SelectedWorkspace = workspace; }
    public void OpenDocument(DocumentBuffer buffer)
    {
        if (SelectedWorkspace?.IsFolder == true) { SelectedWorkspace.Navigate(buffer); return; }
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
        Workspaces.RemoveAt(index); workspace.Dispose();
        foreach (var buffer in buffers) if (!AllBuffers.Contains(buffer)) Documents.Release(buffer);
        if (Workspaces.Count == 0) AddWorkspace();
        else if (wasSelected) SelectedWorkspace = Workspaces[Math.Min(index, Workspaces.Count - 1)];
    }
}
public sealed record RecentPath(string Path)
{
    public string Name => System.IO.Path.GetFileName(Path.TrimEnd(System.IO.Path.DirectorySeparatorChar)) is { Length: > 0 } name ? name : Path;
}
public partial class HomeWorkspaceViewModel : ObservableObject, IDisposable
{
    [ObservableProperty] private DocumentBuffer? buffer;
    [ObservableProperty] private string? folderPath;
    [ObservableProperty] private bool sidebarVisible = true;
    [ObservableProperty] private string filterText = "";
    [ObservableProperty] private string? folderMessage;
    [ObservableProperty] private FolderNode? selectedEntry;
    [ObservableProperty] private ObservableCollection<FolderNode> entries = [];
    private DocumentRegistry? registry;
    private readonly HashSet<DocumentBuffer> retained = [];
    private readonly NavigationHistory<DocumentBuffer> history = new();
    private CancellationTokenSource? filterCancellation;
    private int revision;
    public bool IsFolder => FolderPath is not null;
    private Avalonia.Controls.GridLength sidebarWidth = new(220);
    public Avalonia.Controls.GridLength SidebarSize
    {
        get => HasSidebar ? sidebarWidth : new(0);
        set { if (HasSidebar && value.Value > 0) { sidebarWidth = value; OnPropertyChanged(); } }
    }
    public bool ShowDocumentHeader => IsFolder && HasDocument;
    public bool HasDocument => Buffer is not null;
    public bool ShowEmptyFolder => IsFolder && Buffer is null;
    public bool IsHome => !IsFolder && Buffer is null;
    public bool HasSidebar => IsFolder && SidebarVisible;
    public string FolderTitle => FolderPath is null ? "" : new DirectoryInfo(FolderPath).Name;
    public string Title => IsFolder ? FolderTitle + (AllBuffers.Any(b => b.IsModified) ? " •" : "") : Buffer?.Title ?? "Strona startowa";
    public IEnumerable<DocumentBuffer> AllBuffers => IsFolder ? retained.Concat(Buffer is null ? [] : new[] { Buffer }).Distinct() : Buffer is null ? [] : new[] { Buffer };
    public bool CanBack => history.CanBack;
    public bool CanForward => history.CanForward;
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
    partial void OnBufferChanged(DocumentBuffer? oldValue, DocumentBuffer? newValue)
    {
        if (oldValue is not null && !IsFolder) oldValue.PropertyChanged -= BufferChanged;
        if (newValue is not null && (!IsFolder || retained.Add(newValue))) newValue.PropertyChanged += BufferChanged;
        OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(IsHome)); OnPropertyChanged(nameof(HasDocument)); OnPropertyChanged(nameof(ShowEmptyFolder)); OnPropertyChanged(nameof(ShowDocumentHeader)); UpdateIndicators();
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
    public void Navigate(DocumentBuffer document, bool record = true) { Buffer = document; if (record) history.Visit(document); HistoryChanged(); }
    public void NavigateHistory(int direction) { if (history.Move(direction) is { } document) Navigate(document, false); }
    private void HistoryChanged() { OnPropertyChanged(nameof(CanBack)); OnPropertyChanged(nameof(CanForward)); }
    public void Forget(DocumentBuffer document)
    {
        retained.Remove(document); history.Remove(document); document.PropertyChanged -= BufferChanged;
        if (Buffer == document) Buffer = null;
        HistoryChanged(); OnPropertyChanged(nameof(Title)); UpdateIndicators();
    }
    public void Dispose()
    {
        filterCancellation?.Cancel(); filterCancellation?.Dispose(); filterCancellation = null; revision++;
        foreach (var document in AllBuffers.ToArray()) document.PropertyChanged -= BufferChanged;
        retained.Clear(); Buffer = null;
    }
    public override string ToString() => Title;
}
