using System.Collections.ObjectModel;
using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Noteix.Core;
using Noteix.Editor;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private const string CompareGlyph = "M 4,5.5 Q 2.5,5.5 2.5,7 L 2.5,18 Q 2.5,19.5 4,19.5 L 8,19.5 Q 9.5,19.5 9.5,18 L 9.5,7 Q 9.5,5.5 8,5.5 Z M 16,5.5 Q 14.5,5.5 14.5,7 L 14.5,18 Q 14.5,19.5 16,19.5 L 20,19.5 Q 21.5,19.5 21.5,18 L 21.5,7 Q 21.5,5.5 20,5.5 Z M 11,9.5 L 13,9.5 M 11,15 L 13,15";
    private const string OpenGlyph = "M 2.5,9.5 Q 2.5,8.2 4,8.2 L 8.5,8.2 Q 9.3,8.2 9.8,8.8 L 11.2,10.2 L 19.5,10.2 Q 21.2,10.2 20.9,12 L 20,18 Q 19.8,20.2 17.6,20.2 L 6,20.2 Q 3.8,20.2 3.7,18 Z M 2.5,9.8 Q 2.5,8 2.5,6.2 Q 2.5,4.4 4.3,4.4 L 8.8,4.4 Q 9.5,4.4 10,4.9 L 11.8,6.8 Q 12.3,7.3 13.1,7.3 L 18.6,7.3 Q 20.4,7.3 20.4,9.1";
    private const string CancelGlyph = "M 3.5,3.5 Q 10,10 16.5,16.5 M 16.5,3.5 Q 10,10 3.5,16.5";
    private static readonly SemaphoreSlim ComparisonGate = new(1);
    private HomeWorkspaceViewModel? comparisonWorkspace;
    private readonly HashSet<DocumentBuffer> comparisonBuffers = [];
    private CancellationTokenSource? comparisonCancellation;
    private ComparisonResult? comparisonResult;
    private DocumentBuffer? comparedLeft, comparedRight;
    private bool comparedEnabled;
    private int differenceIndex = -1;
    public Task ComparisonWork { get; private set; } = Task.CompletedTask;
    private sealed record CompareChoice(DocumentBuffer? Buffer, string? Path)
    {
        public override string ToString() => Buffer is not null ? Buffer.Title + (Buffer.Path is { } path ? " — " + path : "") : System.IO.Path.GetFileName(Path) + " — " + Path;
    }
    private void BindComparisonWorkspace()
    {
        if (comparisonWorkspace is not null) comparisonWorkspace.PropertyChanged -= ComparisonWorkspaceChanged;
        comparisonWorkspace = splitWorkspace;
        if (comparisonWorkspace is not null) comparisonWorkspace.PropertyChanged += ComparisonWorkspaceChanged;
        RebindComparisonBuffers();
    }
    private void ComparisonWorkspaceChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is not (nameof(HomeWorkspaceViewModel.Buffer) or nameof(HomeWorkspaceViewModel.ComparisonEnabled) or nameof(HomeWorkspaceViewModel.IsSplit))) return;
        var enabled = comparisonWorkspace is { ComparisonEnabled: true, IsSplit: true };
        if (comparedEnabled == enabled && comparedLeft == comparisonWorkspace?.LeftPanel.Buffer && comparedRight == comparisonWorkspace?.RightPanel.Buffer) return;
        RebindComparisonBuffers();
    }
    private void RebindComparisonBuffers()
    {
        comparedLeft = comparisonWorkspace?.LeftPanel.Buffer; comparedRight = comparisonWorkspace?.RightPanel.Buffer;
        comparedEnabled = comparisonWorkspace is { ComparisonEnabled: true, IsSplit: true };
        foreach (var buffer in comparisonBuffers) buffer.Document.TextChanged -= ComparisonTextChanged;
        comparisonBuffers.Clear();
        if (comparisonWorkspace is { ComparisonEnabled: true, IsSplit: true } workspace)
            foreach (var buffer in new[] { workspace.LeftPanel.Buffer, workspace.RightPanel.Buffer }.OfType<DocumentBuffer>().Distinct())
            { comparisonBuffers.Add(buffer); buffer.Document.TextChanged += ComparisonTextChanged; }
        QueueComparison();
    }
    private void ComparisonTextChanged(object? sender, EventArgs e) => QueueComparison();
    private void ClearComparisonMarks()
    {
        comparisonResult = null; differenceIndex = -1;
        DocumentView.SetDifferences(null, false); RightDocumentView.SetDifferences(null, true);
        PreviousDifferenceButton.IsEnabled = NextDifferenceButton.IsEnabled = false;
    }
    private void QueueComparison()
    {
        comparisonCancellation?.Cancel(); comparisonCancellation?.Dispose(); comparisonCancellation = new();
        ClearComparisonMarks();
        if (comparisonWorkspace is not { ComparisonEnabled: true, IsSplit: true } workspace) return;
        if (workspace.LeftPanel.Buffer is not { } left || workspace.RightPanel.Buffer is not { } right)
        { workspace.ComparisonMessage = "Wybierz dokument dla obu paneli."; return; }
        workspace.ComparisonMessage = "Porównywanie…";
        ComparisonWork = ComputeComparisonAsync(workspace, left, right, comparisonCancellation.Token);
    }
    private async Task ComputeComparisonAsync(HomeWorkspaceViewModel workspace, DocumentBuffer left, DocumentBuffer right, CancellationToken token)
    {
        try
        {
            await Task.Delay(220, token);
            var a = left.Document.Text; var b = right.Document.Text;
            await ComparisonGate.WaitAsync(token);
            ComparisonResult result;
            try { result = await Task.Run(() => TextComparison.Compare(a, b), token); }
            finally { ComparisonGate.Release(); }
            if (token.IsCancellationRequested || comparisonWorkspace != workspace || !workspace.ComparisonEnabled || workspace.LeftPanel.Buffer != left || workspace.RightPanel.Buffer != right) return;
            comparisonResult = result;
            DocumentView.SetDifferences(result, false); RightDocumentView.SetDifferences(result, true);
            PreviousDifferenceButton.IsEnabled = NextDifferenceButton.IsEnabled = result.Hunks.Count > 0;
            UpdateComparisonMessage();
        }
        catch (OperationCanceledException) { }
        catch (ArgumentException ex) { if (!token.IsCancellationRequested && comparisonWorkspace == workspace) workspace.ComparisonMessage = ex.Message; }
    }
    private void UpdateComparisonMessage()
    {
        if (comparisonWorkspace is not { } workspace || comparisonResult is not { } result) return;
        workspace.ComparisonMessage = result.Hunks.Count == 0
            ? result.LineEndingsDiffer ? "Treść identyczna • różne zakończenia linii" : "Dokumenty identyczne"
            : $"{(differenceIndex < 0 ? $"Różnice: {result.Hunks.Count}" : $"Różnica {differenceIndex + 1} z {result.Hunks.Count}")} • +{result.Hunks.Sum(h => h.RightCount)} / −{result.Hunks.Sum(h => h.LeftCount)}";
    }
    public void CompareDocuments(DocumentBuffer left, DocumentBuffer right)
    {
        if (ViewModel.SelectedWorkspace is not { } workspace) return;
        left = RegisterComparisonBuffer(left); right = ReferenceEquals(left, right) ? left : RegisterComparisonBuffer(right);
        DocumentView.SavePosition(); RightDocumentView.SavePosition();
        workspace.Split(); workspace.LeftPanel.Navigate(left); workspace.RightPanel.Navigate(right); workspace.ComparisonEnabled = true;
        RebindComparisonBuffers();
    }
    private DocumentBuffer RegisterComparisonBuffer(DocumentBuffer buffer)
    {
        if (buffer.Path is not { } path) return buffer;
        if (ViewModel.Documents.Find(path) is { } existing) return existing;
        ViewModel.Documents.RegisterSave(buffer, path); return buffer;
    }
    /// <summary>Dialog button with an icon and even text padding. Content stays the plain label, so callers can still match it by text.</summary>
    private static Button DialogAction(string label, string glyph, bool primary = false)
    {
        var button = new Button
        {
            Content = label,
            Padding = new Thickness(14, 8),
            MinWidth = 104,
            HorizontalContentAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalContentAlignment = Avalonia.Layout.VerticalAlignment.Center,
            ContentTemplate = new Avalonia.Controls.Templates.FuncDataTemplate<string>((text, _) => new StackPanel
            {
                Orientation = Avalonia.Layout.Orientation.Horizontal,
                Spacing = 8,
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
                Children =
                {
                    new Avalonia.Controls.Shapes.Path { Classes = { "noteixIcon" }, Data = Avalonia.Media.Geometry.Parse(glyph), Width = 14, Height = 14, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center },
                    new TextBlock { Text = text, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center }
                }
            })
        };
        if (primary) button.Classes.Add("primary");
        return button;
    }
    private async void ChooseComparison(object? sender, RoutedEventArgs e)
    {
        if (ioBusy) return;
        var choices = new ObservableCollection<CompareChoice>(ViewModel.AllBuffers.Select(buffer => new CompareChoice(buffer, buffer.Path)));
        var dialog = CreateDialog("Porównaj dokumenty", 620, 260);
        var left = new ComboBox { ItemsSource = choices, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, SelectedItem = choices.FirstOrDefault(c => c.Buffer == splitWorkspace?.LeftPanel.Buffer) };
        var right = new ComboBox { ItemsSource = choices, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, SelectedItem = choices.FirstOrDefault(c => c.Buffer == splitWorkspace?.RightPanel.Buffer) };
        if (right.SelectedItem is null) right.SelectedItem = choices.FirstOrDefault(c => !Equals(c, left.SelectedItem));
        var compare = DialogAction("Porównaj", CompareGlyph, primary: true); compare.IsEnabled = left.SelectedItem is not null && right.SelectedItem is not null;
        void SelectionChanged(object? _, SelectionChangedEventArgs __) => compare.IsEnabled = left.SelectedItem is not null && right.SelectedItem is not null;
        left.SelectionChanged += SelectionChanged; right.SelectionChanged += SelectionChanged;
        Button Pick(ComboBox target)
        {
            var button = DialogAction("Wybierz plik…", OpenGlyph);
            button.Margin = new Thickness(8, 0, 0, 0); button.MinHeight = 38; button.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
            button.Click += async (_, _) =>
            {
                var picked = await dialog.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Plik do porównania", AllowMultiple = false, FileTypeFilter = [FilePickerFileTypes.All] });
                if (picked.FirstOrDefault()?.TryGetLocalPath() is not { } path) return;
                var choice = choices.FirstOrDefault(c => c.Path is not null && FolderFiles.SamePath(c.Path, path));
                if (choice is null) { choice = new(null, path); choices.Add(choice); }
                target.SelectedItem = choice;
            };
            return button;
        }
        Control Row(ComboBox combo)
        {
            var row = new Grid { ColumnDefinitions = new ColumnDefinitions("*,Auto") }; var pick = Pick(combo); Grid.SetColumn(pick, 1); row.Children.Add(combo); row.Children.Add(pick); return row;
        }
        compare.Click += (_, _) => { if (left.SelectedItem is CompareChoice a && right.SelectedItem is CompareChoice b) dialog.Close((a, b)); };
        var cancel = DialogAction("Anuluj", CancelGlyph); cancel.Click += (_, _) => dialog.Close();
        var layout = new Grid { Margin = new Thickness(20), RowDefinitions = new RowDefinitions("Auto,Auto,Auto,Auto,Auto,*,Auto") };
        void Place(int row, Control control) { Grid.SetRow(control, row); layout.Children.Add(control); }
        TextBlock Caption(string text) => new() { Text = text, Classes = { "dialogLabel" }, Margin = new Thickness(0, 0, 0, 5) };
        var leftRow = Row(left); leftRow.Margin = new Thickness(0, 0, 0, 12);
        Place(0, new TextBlock { Text = "Wybierz dwa dokumenty", FontSize = 16, FontWeight = Avalonia.Media.FontWeight.SemiBold, Margin = new Thickness(0, 0, 0, 14) });
        Place(1, Caption("Lewy dokument")); Place(2, leftRow);
        Place(3, Caption("Prawy dokument")); Place(4, Row(right));
        Place(6, new StackPanel { Orientation = Avalonia.Layout.Orientation.Horizontal, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right, Spacing = 8, Margin = new Thickness(0, 16, 0, 0), Children = { compare, cancel } });
        SetDialogBody(dialog, layout);
        dialog.KeyDown += (_, key) => { if (key.Key == Avalonia.Input.Key.Escape) dialog.Close(); };
        var selection = await dialog.ShowDialog<(CompareChoice, CompareChoice)?>(this);
        if (selection is not { } selected) return;
        await FileAction(async () =>
        {
            var a = await ReadComparisonChoiceAsync(selected.Item1); if (a is null) return;
            var b = await ReadComparisonChoiceAsync(selected.Item2); if (b is null) return;
            CompareDocuments(a, b);
            if (a.Path is not null) RememberPath(a.Path, false); if (b.Path is not null) RememberPath(b.Path, false);
        });
    }
    private async Task<DocumentBuffer?> ReadComparisonChoiceAsync(CompareChoice choice)
    {
        if (choice.Buffer is not null) return choice.Buffer;
        var path = choice.Path!;
        if (ViewModel.Documents.Find(path) is { } existing) return existing;
        if (new FileInfo(path).Length > 20 * 1024 * 1024 && await ChooseAsync("Duży plik", "Ten plik przekracza 20 MB. Otwieranie i edycja mogą potrwać dłużej.", "Otwórz", "Anuluj") != 0) return null;
        try { return new DocumentBuffer(await files.ReadAsync(path)); }
        catch (Exception ex) when (ex is InvalidDataException or System.Text.DecoderFallbackException)
        {
            var encodings = new[] { TextEncoding.Utf8, TextEncoding.Utf16LE, TextEncoding.Utf16BE, TextEncoding.Windows1250 };
            var index = await ChooseAsync("Kodowanie pliku", ex.Message + "\nWybierz kodowanie pliku tekstowego.", "UTF-8", "UTF-16 LE", "UTF-16 BE", "Windows-1250", "Anuluj");
            return index < 0 || index >= encodings.Length ? null : new DocumentBuffer(await files.ReadAsync(path, encodings[index]));
        }
    }
    private void NextDifference(object? sender, RoutedEventArgs e) => MoveDifference(1);
    private void PreviousDifference(object? sender, RoutedEventArgs e) => MoveDifference(-1);
    private void MoveDifference(int direction)
    {
        if (comparisonResult is not { Hunks.Count: > 0 } result) return;
        differenceIndex = differenceIndex < 0 ? direction > 0 ? 0 : result.Hunks.Count - 1 : (differenceIndex + direction + result.Hunks.Count) % result.Hunks.Count;
        var hunk = result.Hunks[differenceIndex];
        DocumentView.GoToDifference(hunk.LeftStart + 1); RightDocumentView.GoToDifference(hunk.RightStart + 1);
        DocumentView.SetDifferences(result, false, differenceIndex); RightDocumentView.SetDifferences(result, true, differenceIndex); UpdateComparisonMessage();
    }
    private void StopComparison(object? sender, RoutedEventArgs e) { if (comparisonWorkspace is { } workspace) workspace.ComparisonEnabled = false; }
    private void ReleaseComparison()
    {
        comparisonCancellation?.Cancel(); comparisonCancellation?.Dispose(); comparisonCancellation = null;
        if (comparisonWorkspace is not null) comparisonWorkspace.PropertyChanged -= ComparisonWorkspaceChanged;
        foreach (var buffer in comparisonBuffers) buffer.Document.TextChanged -= ComparisonTextChanged; comparisonBuffers.Clear();
    }
}
