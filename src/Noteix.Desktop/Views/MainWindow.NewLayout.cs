using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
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
            ActiveView.Editor.Focus();
        }
        else
        {
            ViewModel.AddWorkspaceCommand.Execute(null);
            if (settings.NewTabOpensBlankDocument)
            {
                ViewModel.OpenDocument(new DocumentBuffer());
                Status.Text = "Nowy dokument • Ctrl+S, aby zapisać";
                ActiveView.Editor.Focus();
            }
            else
            {
                Status.Text = "Strona startowa";
            }
        }
        ScheduleEnsureActiveTabVisible();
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
    private const string MenuFolderGlyph = "M 3,6 Q 3,4 5,4 L 9,4 Q 10,4 10.7,4.8 L 11.7,6 L 18,6 Q 20.5,6 20.5,8.5 L 20.5,17.5 Q 20.5,20 18,20 L 5,20 Q 3,20 3,17.5 Z M 3.2,9.5 L 20.3,9.5";
    private const string MenuNewFileGlyph = "M 4,2 L 9.5,2 Q 10,2 10.5,2.4 L 13.6,5.5 Q 14,6 14,6.5 L 14,17 Q 14,18 13,18 L 4,18 Q 3,18 3,17 L 3,3 Q 3,2 4,2 Z M 9.5,2.4 L 9.5,6 Q 9.5,7 10.5,7 L 13.5,7 M 8.5,9.5 L 8.5,15.5 M 5.5,12.5 L 11.5,12.5";
    private const string MenuNewFolderGlyph = "M 3,6 Q 3,4.5 4.5,4.5 L 8,4.5 Q 9,4.5 9.6,5.2 L 10.8,6.5 L 17,6.5 Q 19,6.5 19,8.5 L 19,16 Q 19,18 17,18 L 4.5,18 Q 3,18 3,16 Z M 11,9.8 L 11,15 M 8.3,12.4 L 13.7,12.4";
    public ContextMenu BuildProjectMenu()
    {
        var menu = new ContextMenu();
        foreach (var project in ViewModel.Workspaces.Where(w => w.IsFolder).ToArray())
        {
            var item = new MenuItem
            {
                Header = project.FolderTitle,
                Icon = MenuIcon(MenuFolderGlyph),
                FontWeight = ReferenceEquals(project, ViewModel.SelectedWorkspace) ? Avalonia.Media.FontWeight.SemiBold : Avalonia.Media.FontWeight.Normal
            };
            item.Click += (_, _) => ViewModel.SelectedWorkspace = project;
            menu.Items.Add(item);
        }
        if (ViewModel.SelectedWorkspace is { IsFolder: true } currentProject)
        {
            var closeProject = new MenuItem { Header = "Zamknij projekt", Icon = MenuIcon("M 4,4 Q 10,10 16,16 M 16,4 Q 10,10 4,16") };
            closeProject.Click += async (_, _) => await FileAction(() => CloseProjectAsync(currentProject));
            menu.Items.Add(closeProject);
        }
        if (menu.Items.Count > 0) menu.Items.Add(new Separator());
        var loose = new MenuItem { Header = "Bez projektu", Icon = MenuIcon("M 2.5,9.5 L 10,3 L 17.5,9.5 M 4.5,8.5 L 4.5,16.5 Q 4.5,17.5 5.5,17.5 L 14.5,17.5 Q 15.5,17.5 15.5,16.5 L 15.5,8.5") };
        loose.Click += (_, _) => ViewModel.SwitchToLoose();
        menu.Items.Add(loose);
        var open = new MenuItem { Header = "Otwórz folder…", Icon = MenuIcon("M 3,6 Q 3,3.5 5.5,3.5 L 9.5,3.5 Q 10.5,3.5 11.2,4.3 L 12.5,5.8 L 18.8,5.8 Q 21.5,5.8 21.5,8.5 L 21.5,17.5 Q 21.5,20.5 18.5,20.5 L 5.5,20.5 Q 2.5,20.5 2.5,17.5 Z M 3,9.5 L 21,9.5") };
        open.Click += OpenFolder;
        menu.Items.Add(open);
        return menu;
    }
    private void ShowProjectMenu(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;
        BuildProjectMenu().Open(button);
    }
    private async Task CloseProjectAsync(HomeWorkspaceViewModel project)
    {
        await CloseWorkspaceAsync(project);
        if (ViewModel.Workspaces.Contains(project)) return;
        if (ViewModel.SelectedWorkspace is not { IsHome: true })
        {
            if (ViewModel.Workspaces.FirstOrDefault(w => w.IsHome) is { } home) ViewModel.SelectedWorkspace = home;
            else ViewModel.AddWorkspaceCommand.Execute(null);
        }
        ScheduleEnsureActiveTabVisible();
    }
    public ContextMenu BuildProjectAddMenu(HomeWorkspaceViewModel workspace)
    {
        var root = workspace.FolderPath ?? "";
        var parent = root;
        if (workspace.SelectedEntry is { IsPlaceholder: false } node)
            parent = node.IsDirectory ? node.Path : Path.GetDirectoryName(node.Path) ?? root;
        var menu = new ContextMenu { Placement = PlacementMode.BottomEdgeAlignedLeft };
        MenuItem Entry(string label, string glyph, bool directory)
        {
            var item = new MenuItem { Header = label, Icon = MenuIcon(glyph) };
            item.Click += async (_, _) =>
            {
                menu.Close();
                await FileAction(() => CreateProjectEntryAsync(workspace, parent, directory));
            };
            return item;
        }
        menu.Items.Add(Entry("Nowy plik…", MenuNewFileGlyph, false));
        menu.Items.Add(Entry("Nowy folder…", MenuNewFolderGlyph, true));
        return menu;
    }
    private void ShowProjectAddMenu(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button || ViewModel.SelectedWorkspace is not { FolderPath: { } } workspace) return;
        BuildProjectAddMenu(workspace).Open(button);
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
