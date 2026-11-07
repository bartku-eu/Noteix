using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Noteix.Core;
using Noteix.Editor;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private readonly TextFileStore files = new();
    private bool ioBusy;
    private bool closingPrompt;
    private bool allowClose;
    private MainWindowViewModel ViewModel => (MainWindowViewModel)DataContext!;
    public Task OpenArgumentAsync(string path) => FileAction(() => OpenPathAsync(path));
    private void InitializeEditorIntegration()
    {
        foreach (var pane in new[] { DocumentView, RightDocumentView })
            pane.ReopenRequested += encoding => { Activate(pane == RightDocumentView); _ = FileAction(async () => await ReopenAsync(encoding)); };
        Closing += OnClosing;
    }
    private async Task FileAction(Func<Task> action)
    {
        if (ioBusy) { Status.Text = "Poczekaj na zakończenie operacji na pliku."; return; }
        ioBusy = true;
        DocumentView.Editor.IsReadOnly = RightDocumentView.Editor.IsReadOnly = true;
        try { await action(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or NotSupportedException or System.Text.DecoderFallbackException or System.Text.EncoderFallbackException)
        {
            Status.Text = "Operacja nie powiodła się.";
            await ChooseAsync("Nie udało się wykonać operacji", ex.Message, "OK");
        }
        finally { ioBusy = false; DocumentView.Editor.IsReadOnly = RightDocumentView.Editor.IsReadOnly = false; }
    }
    private void NewDocument(object? sender, RoutedEventArgs e)
    {
        if (!ioBusy) { ViewModel.OpenDocument(new DocumentBuffer()); Status.Text = "Nowy dokument • Ctrl+S, aby zapisać"; ActiveView.Editor.Focus(); }
    }
    private async void OpenDocument(object? sender, RoutedEventArgs e) => await FileAction(async () =>
    {
        var paths = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Otwórz plik", AllowMultiple = false, FileTypeFilter = [new FilePickerFileType("Pliki tekstowe i kod") { Patterns = ["*.txt", "*.log", "*.html", "*.css", "*.js", "*.json", "*.cs", "*.csx", "*.xaml", "*.axaml", "*.csproj", "*.props", "*.targets", "*.config", "*.resx", "*.slnx", "*.razor", "*.cshtml", "*.ts", "*.tsx", "*.jsx", "*.scss", "*.jsonc", "*.xml", "*.yaml", "*.yml", "*.md", "*.ini", "*.sql"] }, FilePickerFileTypes.All] });
        if (paths.Count > 0 && paths[0].TryGetLocalPath() is { } path) await OpenPathAsync(path);
    });
    public async Task OpenPathAsync(string path)
    {
        if (Directory.Exists(path)) { await OpenFolderPathAsync(path); return; }
        if (ViewModel.Documents.Find(path) is { } existing) { ViewModel.OpenDocument(existing); RememberPath(path, false); return; }
        if (new FileInfo(path).Length > 20 * 1024 * 1024 && await ChooseAsync("Duży plik", "Ten plik przekracza 20 MB. Otwieranie i edycja mogą potrwać dłużej.", "Otwórz", "Anuluj") != 0) return;
        LoadedText loaded;
        try { loaded = await files.ReadAsync(path); }
        catch (Exception ex) when (ex is InvalidDataException or System.Text.DecoderFallbackException)
        {
            var encodings = new[] { TextEncoding.Utf8, TextEncoding.Utf16LE, TextEncoding.Utf16BE, TextEncoding.Windows1250 };
            var choice = await ChooseAsync("Kodowanie pliku", ex.Message + "\nWybierz kodowanie, jeśli jest to plik tekstowy.", "UTF-8", "UTF-16 LE", "UTF-16 BE", "Windows-1250", "Anuluj");
            if (choice < 0 || choice >= encodings.Length) return;
            loaded = await files.ReadAsync(path, encodings[choice]);
        }
        ViewModel.OpenDocument(ViewModel.Documents.Open(loaded));
        RememberPath(path, false);
        Status.Text = loaded.Content.IsGuessed ? "Kodowanie rozpoznane heurystycznie (≈). Możesz je zmienić na pasku stanu." : "Plik otwarty";
        ActiveView.Editor.Focus();
    }
    private async void SaveDocument(object? sender, RoutedEventArgs e) => await FileAction(async () => { if (ViewModel.SelectedWorkspace?.Buffer is { } buffer) await SaveAsync(buffer); });
    private async Task<bool> SaveAsync(DocumentBuffer buffer, bool saveAs = false)
    {
        var path = buffer.Path;
        if (path is null || saveAs)
        {
            var target = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions { Title = "Zapisz jako", SuggestedFileName = path is null ? "Bez nazwy.txt" : Path.GetFileName(path), DefaultExtension = "txt", ShowOverwritePrompt = false, FileTypeChoices = [FilePickerFileTypes.All] });
            path = target?.TryGetLocalPath();
            if (path is null) return false;
        }
        path = Path.GetFullPath(path);
        if (ViewModel.Documents.Find(path) is { } other && other != buffer) throw new InvalidOperationException("Docelowy plik jest już otwarty. Wybierz jego kartę lub inną nazwę.");
        var samePath = buffer.Path is not null && string.Equals(path, buffer.Path, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal);
        string? expected = samePath ? buffer.Fingerprint : null;
        if (!samePath && File.Exists(path))
        {
            if (await ChooseAsync("Zastąpić plik?", $"Plik „{Path.GetFileName(path)}” już istnieje. Zastąpić jego zawartość?", "Zastąp", "Anuluj") != 0) return false;
            expected = TextFileStore.Fingerprint(await File.ReadAllBytesAsync(path));
        }
        var snapshot = buffer.Document.Text;
        var encoding = buffer.Encoding;
        var fingerprint = await files.SaveAsync(path, snapshot, encoding, expected);
        ViewModel.Documents.RegisterSave(buffer, path);
        buffer.AcceptSave(path, fingerprint, snapshot, encoding);
        RememberPath(path, false);
        await RefreshFolderViewsAsync();
        Status.Text = "Zapisano: " + Path.GetFileName(path);
        return !buffer.IsModified;
    }
    private async Task<bool> ProtectAsync(DocumentBuffer buffer, bool recordDiscard = false)
    {
        if (!buffer.IsModified && buffer.ExternalMessage is null) return true;
        var choice = await ChooseAsync("Niezapisane zmiany", $"{(buffer.ExternalMessage is { } external ? external + "\n\n" : "")}Zapisać zmiany w dokumencie „{buffer.Title.TrimEnd(' ', '•')}”?", "Zapisz", "Nie zapisuj", "Anuluj");
        if (choice == 1 && recordDiscard) discardedAtExit.Add(buffer);
        return choice == 1 || (choice == 0 && await SaveAsync(buffer));
    }
    private async Task CloseWorkspaceAsync(HomeWorkspaceViewModel workspace)
    {
        foreach (var buffer in workspace.AllBuffers.ToArray())
            if (!ViewModel.IsShared(buffer, workspace) && !await ProtectAsync(buffer)) return;
        ViewModel.CloseWorkspaceCommand.Execute(workspace);
    }
    private async void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        if (DataContext is not MainWindowViewModel) return;
        if (allowClose) return;
        if (!ViewModel.AllBuffers.Any(b => b.IsModified || b.ExternalMessage is not null) && !ioBusy) { FinalizeSessionClose(); return; }
        e.Cancel = true;
        if (closingPrompt || ioBusy) return;
        closingPrompt = true; discardedAtExit.Clear();
        try
        {
            await FileAction(async () =>
            {
                var approved = new List<(DocumentBuffer Buffer, string Text, TextEncoding Encoding)>();
                foreach (var buffer in ViewModel.AllBuffers.ToArray())
                {
                    if (!await ProtectAsync(buffer, true)) return;
                    approved.Add((buffer, buffer.Document.Text, buffer.Encoding));
                }
                if (approved.Any(item => item.Buffer.Document.Text != item.Text || item.Buffer.Encoding != item.Encoding)) return;
                FinalizeSessionClose(); allowClose = true; Close();
            });
        }
        finally { closingPrompt = false; if (!allowClose) { discardedAtExit.Clear(); MarkSessionDirty(); } }
    }
    private async Task ReopenAsync(TextEncoding encoding)
    {
        var workspace = ViewModel.SelectedWorkspace;
        var buffer = workspace?.Buffer;
        if (buffer?.Path is null) { Status.Text = "Najpierw zapisz dokument."; return; }
        if (!await ProtectAsync(buffer)) return;
        var loaded = await files.ReadAsync(buffer.Path, encoding);
        buffer.Reload(loaded);
        Status.Text = "Ponownie otwarto plik: " + DocumentPane.EncodingLabel(encoding);
    }
    private async Task<int> ChooseAsync(string title, string message, params string[] choices)
    {
        var dialog = CreateDialog(title, 460, 240);
        dialog.CanResize = true; dialog.MinWidth = 320; dialog.MinHeight = 180;
        var buttons = new WrapPanel { HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right };
        for (var index = 0; index < choices.Length; index++)
        {
            var result = index;
            var button = new Button { Content = choices[index], Margin = new Avalonia.Thickness(4), MinHeight = 38 };
            button.Click += (_, _) => dialog.Close(result); buttons.Children.Add(button);
        }
        var layout = new Grid { RowDefinitions = new RowDefinitions("*,Auto"), Margin = new Avalonia.Thickness(20) };
        layout.Children.Add(new ScrollViewer { Content = new TextBlock { Text = message, TextWrapping = Avalonia.Media.TextWrapping.Wrap } });
        Grid.SetRow(buttons, 1); layout.Children.Add(buttons); dialog.Content = layout;
        // Native close button and Escape both cancel, never imply consent to discard.
        dialog.KeyDown += (_, key) => { if (key.Key == Key.Escape) dialog.Close(-1); };
        var resultTask = dialog.ShowDialog<int?>(this);
        var value = await resultTask;
        return value ?? -1;
    }
    private void ShowFind(object? sender, RoutedEventArgs e) => ActiveView.OpenSearch(false);
    private void ToolbarAction(object? sender, RoutedEventArgs e)
    {
        if (ioBusy) return;
        switch ((sender as Button)?.Tag as string)
        {
            case "Otwórz": OpenDocument(sender, e); break;
            case "Zapisz": SaveDocument(sender, e); break;
            case "Zapisz jako": _ = FileAction(async () => { if (ViewModel.SelectedWorkspace?.Buffer is { } b) await SaveAsync(b, true); }); break;
            case "Cofnij": ActiveView.Editor.Undo(); break;
            case "Ponów": ActiveView.Editor.Redo(); break;
            case "Kopiuj": ActiveView.Editor.Copy(); break;
            case "Wklej": ActiveView.Editor.Paste(); break;
            case "Wytnij": ActiveView.Editor.Cut(); break;
            case "Zamień": ActiveView.OpenSearch(true); break;
        }
    }
    private void ShowEditorMenu(object? sender, RoutedEventArgs e)
    {
        var menu = new ContextMenu();
        void Add(string label, Action action) { var item = new MenuItem { Header = label }; item.Click += (_, _) => action(); menu.Items.Add(item); }
        Add("Otwórz folder…", () => OpenFolder(this, new RoutedEventArgs()));
        Add("Pokaż/ukryj pliki projektu", () => { if (ViewModel.SelectedWorkspace is { } workspace) workspace.SidebarVisible = !workspace.SidebarVisible; });
        Add("Porównaj dwa dokumenty…", () => ChooseComparison(this, new RoutedEventArgs()));
        Add("Podziel edytor / jeden panel", () => ToggleSplit(this, new RoutedEventArgs()));
        Add("Synchronizacja przewijania — włącz/wyłącz", () => ToggleScrollSync(this, new RoutedEventArgs()));
        var documents = new MenuItem { Header = "Dokumenty w tej karcie" };
        foreach (var buffer in ViewModel.SelectedWorkspace?.AllBuffers ?? [])
        {
            var item = new MenuItem { Header = buffer.Title };
            item.Click += (_, _) => { if (!ioBusy) ViewModel.SelectedWorkspace?.Navigate(buffer); }; documents.Items.Add(item);
        }
        menu.Items.Add(documents);
        Add("Przejdź do wiersza… (Ctrl+G)", () => _ = GoToLineAsync());
        Add("Powiększ (Ctrl++)", () => ActiveView.ChangeZoom(10)); Add("Pomniejsz (Ctrl+-)", () => ActiveView.ChangeZoom(-10));
        menu.Items.Add(new Separator());
        Add("Ustawienia…", () => ShowSettings(this, new RoutedEventArgs()));
        menu.Placement = Avalonia.Controls.PlacementMode.BottomEdgeAlignedRight;
        menu.Open((Button)sender!);
    }
    private async Task GoToLineAsync()
    {
        var dialog = CreateDialog("Przejdź do wiersza", 340, 180);
        var line = new NumericUpDown { Minimum = 1, Maximum = ActiveView.Editor.Document.LineCount, Value = ActiveView.Editor.TextArea.Caret.Line };
        var go = new Button { Content = "Przejdź" }; go.Click += (_, _) => { ActiveView.Editor.ScrollToLine((int)(line.Value ?? 1)); ActiveView.Editor.TextArea.Caret.Line = (int)(line.Value ?? 1); dialog.Close(); ActiveView.Editor.Focus(); };
        dialog.Content = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 12, Children = { line, go } }; await dialog.ShowDialog(this);
    }
    private async Task ChooseFontAsync()
    {
        var dialog = CreateDialog("Czcionka edytora", 380, 230);
        var family = new TextBox { Text = ActiveView.Editor.FontFamily.Name, Watermark = "Nazwa czcionki" };
        var size = new NumericUpDown { Minimum = 8, Maximum = 40, Value = (decimal)ActiveView.Editor.FontSize };
        var apply = new Button { Content = "Zastosuj" }; apply.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(family.Text)) ActiveView.SetFont(family.Text, (double)(size.Value ?? 14)); dialog.Close(); };
        dialog.Content = new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 12, Children = { family, size, apply } }; await dialog.ShowDialog(this);
    }
}
