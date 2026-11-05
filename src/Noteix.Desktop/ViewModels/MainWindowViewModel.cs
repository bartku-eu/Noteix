using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
namespace Noteix.Desktop.ViewModels;
public partial class MainWindowViewModel : ViewModelBase
{
 public ObservableCollection<string> Workspaces { get; } = ["Strona startowa"];
 [ObservableProperty] private string? selectedWorkspace = "Strona startowa";
 [RelayCommand] private void AddWorkspace() { var title = "Strona startowa " + (Workspaces.Count + 1); Workspaces.Add(title); SelectedWorkspace = title; }
}
