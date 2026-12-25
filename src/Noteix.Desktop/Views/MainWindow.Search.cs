using System.Collections.ObjectModel;
using System.Text.RegularExpressions;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Noteix.Core;

namespace Noteix.Desktop.Views;

public sealed record SearchResultRow(string Path, int Line, int Column, int Length, string Display);

public partial class MainWindow
{
    private readonly ObservableCollection<SearchResultRow> projectSearchRows = [];
    private CancellationTokenSource? projectSearchCancellation;

    private void InitializeProjectSearch()
    {
        ProjectSearchResults.ItemsSource = projectSearchRows;
    }

    private void OpenProjectSearch(object? sender, RoutedEventArgs e) => OpenProjectSearch();

    public void OpenProjectSearch()
    {
        if (ViewModel.SelectedWorkspace?.FolderPath is null)
        {
            ViewModel.NotificationText = "Wyszukiwanie w plikach wymaga otwartego folderu projektu.";
            return;
        }
        ViewModel.SelectedWorkspace.SidebarVisible = true;
        ProjectSearchPanel.IsVisible = true;
        ProjectSearchQuery.Focus(); ProjectSearchQuery.SelectAll();
        if (string.IsNullOrWhiteSpace(ProjectSearchQuery.Text) && ActiveView.Editor.SelectionLength > 0 && !ActiveView.Editor.SelectedText.Contains('\n')) ProjectSearchQuery.Text = ActiveView.Editor.SelectedText;
    }

    private void CloseProjectSearch(object? sender, RoutedEventArgs e) => CloseProjectSearch();

    private void CloseProjectSearch()
    {
        projectSearchCancellation?.Cancel(); projectSearchCancellation?.Dispose(); projectSearchCancellation = null;
        ProjectSearchPanel.IsVisible = false;
        ActiveView.Editor.Focus();
    }

    private void ProjectSearchKey(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter) { RunProjectSearch(sender, e); e.Handled = true; }
        else if (e.Key == Key.Escape) { CloseProjectSearch(); e.Handled = true; }
    }

    private void CancelProjectSearch(object? sender, RoutedEventArgs e)
    {
        projectSearchCancellation?.Cancel();
        ProjectSearchStatus.Text = "Anulowanie…";
    }

    private async void RunProjectSearch(object? sender, RoutedEventArgs e) => await RunProjectSearchAsync();

    public async Task RunProjectSearchAsync()
    {
        var root = ViewModel.SelectedWorkspace?.FolderPath;
        var query = ProjectSearchQuery.Text ?? "";
        if (root is null) { ProjectSearchStatus.Text = "Otwórz folder projektu."; return; }
        if (string.IsNullOrWhiteSpace(query)) { ProjectSearchStatus.Text = "Wpisz szukany tekst."; projectSearchRows.Clear(); return; }
        projectSearchCancellation?.Cancel(); projectSearchCancellation?.Dispose();
        var cancellation = new CancellationTokenSource(); projectSearchCancellation = cancellation; var token = cancellation.Token;
        var request = new ProjectSearchRequest(root, query, new SearchOptions(ProjectSearchCase.IsChecked == true, ProjectSearchWhole.IsChecked == true, ProjectSearchRegex.IsChecked == true), ProjectSearchInclude.Text, ProjectSearchExclude.Text);
        var overrides = new Dictionary<string, string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        foreach (var buffer in ViewModel.AllBuffers) if (buffer.Path is { } path) overrides[Path.GetFullPath(path)] = buffer.Document.Text;
        ProjectSearchStatus.Text = "Szukam…"; projectSearchRows.Clear();
        try
        {
            var result = await Task.Run(() => ProjectSearch.Search(request, token, overrides), token);
            if (token.IsCancellationRequested) { ProjectSearchStatus.Text = "Anulowano."; return; }
            foreach (var file in result.Files)
            {
                var relative = Path.GetRelativePath(root, file.Path);
                foreach (var match in file.Matches)
                    projectSearchRows.Add(new SearchResultRow(file.Path, match.Line, match.Column, match.Length, $"{relative}:{match.Line}:{match.Column}  {match.Preview}"));
            }
            ProjectSearchStatus.Text = result.TotalMatches == 0
                ? "Nie znaleziono."
                : $"Wyniki: {result.TotalMatches} w {result.Files.Count} plikach" + (result.Truncated ? " (limit wyników)" : "") + (result.Errors.Count > 0 ? " • " + result.Errors[0] : "");
        }
        catch (OperationCanceledException) { ProjectSearchStatus.Text = "Anulowano."; }
        catch (Exception ex) when (ex is ArgumentException or RegexMatchTimeoutException or IOException or UnauthorizedAccessException) { ProjectSearchStatus.Text = ex is RegexMatchTimeoutException ? "Wyszukiwanie trwało zbyt długo." : ex.Message; }
        finally { if (ReferenceEquals(projectSearchCancellation, cancellation)) { projectSearchCancellation = null; cancellation.Dispose(); } }
    }

    private void ProjectSearchResultSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (ProjectSearchResults.SelectedItem is not SearchResultRow row) return;
        _ = FileAction(async () =>
        {
            await OpenPathAsync(row.Path);
            var editor = ActiveView.Editor; var document = editor.Document;
            var line = Math.Clamp(row.Line, 1, document.LineCount); var lineObject = document.GetLineByNumber(line);
            var offset = Math.Clamp(lineObject.Offset + row.Column - 1, lineObject.Offset, lineObject.EndOffset);
            editor.CaretOffset = offset; editor.Select(offset, Math.Min(row.Length, lineObject.EndOffset - offset));
            editor.ScrollToLine(line); editor.Focus();
        });
    }
}
