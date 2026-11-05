using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Noteix.Desktop.ViewModels;
public partial class MainWindowViewModel : ViewModelBase
{
 public ObservableCollection<HomeWorkspaceViewModel> Workspaces { get; } = [new()];
 [ObservableProperty] private HomeWorkspaceViewModel? selectedWorkspace;
 public MainWindowViewModel() => SelectedWorkspace = Workspaces[0];
 [RelayCommand] private void AddWorkspace()
 {
  var workspace = new HomeWorkspaceViewModel();
  Workspaces.Add(workspace);
  SelectedWorkspace = workspace;
 }
 [RelayCommand] private void CloseWorkspace(HomeWorkspaceViewModel? workspace)
 {
  if (workspace is null) return;
  var index = Workspaces.IndexOf(workspace);
  if (index < 0) return;
  var wasSelected = SelectedWorkspace == workspace;
  Workspaces.RemoveAt(index);
  if (Workspaces.Count == 0) AddWorkspace();
  else if (wasSelected) SelectedWorkspace = Workspaces[Math.Min(index, Workspaces.Count - 1)];
 }
}

public sealed class HomeWorkspaceViewModel
{
 public string Title => "Strona startowa";
 public override string ToString() => Title;
}
