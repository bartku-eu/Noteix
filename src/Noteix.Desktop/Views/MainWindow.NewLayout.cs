using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Noteix.Core;
using Noteix.Editor;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private void ToggleTopSearch(object? sender, RoutedEventArgs e)
    {
        if (TopSearchPanel.IsVisible) HideTopSearch();
        else ShowTopSearch();
    }
    private void ShowTopSearch()
    {
        TopSearchPanel.IsVisible = true;
        TopSearchButton.IsVisible = false;
        TopSearchBox.Focus();
        TopSearchBox.SelectAll();
    }
    private void HideTopSearch(object? sender, RoutedEventArgs e) => HideTopSearch();
    private void HideTopSearch()
    {
        TopSearchPanel.IsVisible = false;
        TopSearchButton.IsVisible = true;
        TopSearchBox.Text = "";
        ActiveView.Editor.Focus();
    }
    private void TopSearchKey(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { HideTopSearch(); e.Handled = true; return; }
        if (e.Key != Key.Enter) return;
        e.Handled = true;
        var query = (TopSearchBox.Text ?? "").Trim();
        if (ViewModel.SelectedWorkspace?.FolderPath is not null)
        {
            OpenProjectSearch();
            ProjectSearchQuery.Text = query;
            _ = RunProjectSearchAsync();
        }
        else
        {
            HideTopSearch();
            ShowFind(sender, e);
            if (query.Length > 0 && ActiveView.FindControl<TextBox>("Query") is { } box)
            {
                box.Text = query;
                ActiveView.Editor.Focus();
            }
        }
    }
    private void AddTab(object? sender, RoutedEventArgs e)
    {
        if (ioBusy) return;
        if (ViewModel.SelectedWorkspace?.IsFolder == true)
        {
            ViewModel.OpenDocument(new DocumentBuffer());
            Status.Text = "Nowa karta • Ctrl+S, aby zapisać";
        }
        else
        {
            ViewModel.AddWorkspaceCommand.Execute(null);
            ViewModel.OpenDocument(new DocumentBuffer());
            Status.Text = "Nowy dokument • Ctrl+S, aby zapisać";
        }
        ScheduleEnsureActiveTabVisible();
        ActiveView.Editor.Focus();
    }
    private void SplitVertical(object? sender, RoutedEventArgs e)
    {
        if (ioBusy || ViewModel.SelectedWorkspace is not { } workspace) return;
        if (workspace.IsSplit && workspace.SplitOrientation == SplitOrientation.Vertical) { DocumentView.SavePosition(); RightDocumentView.SavePosition(); workspace.ClosePanel(true); }
        else SetSplitOrientation(SplitOrientation.Vertical);
    }
    private void SplitHorizontal(object? sender, RoutedEventArgs e)
    {
        if (ioBusy || ViewModel.SelectedWorkspace is not { } workspace) return;
        if (workspace.IsSplit && workspace.SplitOrientation == SplitOrientation.Horizontal) { DocumentView.SavePosition(); RightDocumentView.SavePosition(); workspace.ClosePanel(true); }
        else SetSplitOrientation(SplitOrientation.Horizontal);
    }
    private void ShowProjectMenu(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;
        var menu = new ContextMenu();
        foreach (var project in ViewModel.Workspaces.Where(w => w.IsFolder).ToArray())
        {
            var item = new MenuItem { Header = project.FolderTitle };
            item.Click += (_, _) => ViewModel.SelectedWorkspace = project;
            menu.Items.Add(item);
        }
        if (menu.Items.Count > 0) menu.Items.Add(new Separator());
        var loose = new MenuItem { Header = "Bez projektu" };
        loose.Click += (_, _) => ViewModel.SwitchToLoose();
        menu.Items.Add(loose);
        var open = new MenuItem { Header = "Otwórz folder…" };
        open.Click += OpenFolder;
        menu.Items.Add(open);
        menu.Open(button);
    }
    private async void NewProjectFile(object? sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedWorkspace is { FolderPath: { } root } workspace) await CreateProjectEntryAsync(workspace, root, false);
    }
    private void LooseTabSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox { SelectedItem: HomeWorkspaceViewModel workspace } && DataContext is MainWindowViewModel vm && !workspace.IsFolder && !ReferenceEquals(vm.SelectedWorkspace, workspace))
            vm.SelectedWorkspace = workspace;
        ScheduleEnsureActiveTabVisible();
    }
    private void FolderTabSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (sender is ListBox { SelectedItem: DocumentBuffer buffer } && ViewModel.SelectedWorkspace is { IsFolder: true } workspace && !ReferenceEquals(workspace.Buffer, buffer))
            workspace.ActiveTab = buffer;
        ScheduleEnsureActiveTabVisible();
    }
    private async void CloseFolderTab(object? sender, RoutedEventArgs e)
    {
        e.Handled = true;
        if (sender is not Button { Tag: DocumentBuffer buffer } || ViewModel.SelectedWorkspace is not { IsFolder: true } workspace) return;
        await CloseFolderBufferAsync(workspace, buffer);
    }
    private async Task CloseFolderBufferAsync(HomeWorkspaceViewModel workspace, DocumentBuffer buffer)
    {
        if (!await ProtectAsync(buffer)) return;
        var wasActive = ReferenceEquals(workspace.Buffer, buffer);
        var index = workspace.OpenTabs.IndexOf(buffer);
        workspace.Forget(buffer);
        if (!ViewModel.IsShared(buffer, workspace)) ViewModel.Documents.Release(buffer);
        if (wasActive && workspace.OpenTabs.Count > 0)
            workspace.ActiveTab = workspace.OpenTabs[Math.Clamp(index, 0, workspace.OpenTabs.Count - 1)];
        ScheduleEnsureActiveTabVisible();
        await RefreshFolderViewsAsync();
    }
}
