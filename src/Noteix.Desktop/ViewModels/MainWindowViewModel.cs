using System.Collections.ObjectModel;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Noteix.Editor;
namespace Noteix.Desktop.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    public ObservableCollection<HomeWorkspaceViewModel> Workspaces { get; } = [new()];
    [ObservableProperty] private HomeWorkspaceViewModel? selectedWorkspace;
    public DocumentRegistry Documents { get; } = new();
    public MainWindowViewModel() => SelectedWorkspace = Workspaces[0];
    [RelayCommand]
    private void AddWorkspace()
    {
        var workspace = new HomeWorkspaceViewModel(); Workspaces.Add(workspace); SelectedWorkspace = workspace;
    }
    public void OpenDocument(DocumentBuffer buffer)
    {
        if (Workspaces.FirstOrDefault(w => w.Buffer == buffer) is { } existing) { SelectedWorkspace = existing; return; }
        if (SelectedWorkspace?.IsHome != true) AddWorkspace();
        SelectedWorkspace!.Buffer = buffer;
    }
    [RelayCommand]
    private void CloseWorkspace(HomeWorkspaceViewModel? workspace)
    {
        if (workspace is null) return;
        var index = Workspaces.IndexOf(workspace); if (index < 0) return;
        var wasSelected = SelectedWorkspace == workspace;
        var buffer = workspace.Buffer;
        Workspaces.RemoveAt(index);
        workspace.Buffer = null;
        if (buffer is not null && !Workspaces.Any(w => w.Buffer == buffer)) Documents.Release(buffer);
        if (Workspaces.Count == 0) AddWorkspace();
        else if (wasSelected) SelectedWorkspace = Workspaces[Math.Min(index, Workspaces.Count - 1)];
    }
}
public partial class HomeWorkspaceViewModel : ObservableObject
{
    [ObservableProperty] private DocumentBuffer? buffer;
    public bool IsHome => Buffer is null;
    public string Title => Buffer?.Title ?? "Strona startowa";
    partial void OnBufferChanged(DocumentBuffer? oldValue, DocumentBuffer? newValue)
    {
        if (oldValue is not null) oldValue.PropertyChanged -= BufferChanged;
        if (newValue is not null) newValue.PropertyChanged += BufferChanged;
        OnPropertyChanged(nameof(Title)); OnPropertyChanged(nameof(IsHome));
    }
    private void BufferChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName == nameof(DocumentBuffer.Title)) OnPropertyChanged(nameof(Title)); }
    public override string ToString() => Title;
}
