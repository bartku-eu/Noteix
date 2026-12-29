using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Primitives.PopupPositioning;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System.Text;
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
        if (settings.TrimTrailingWhitespaceOnSave) TrimTrailingWhitespace(buffer);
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
    private static string TrimEnds(string text)
    {
        var builder = new StringBuilder(text.Length);
        var i = 0;
        while (i < text.Length)
        {
            var end = i;
            while (end < text.Length && text[end] != '\r' && text[end] != '\n') end++;
            var contentEnd = end;
            while (contentEnd > i && (text[contentEnd - 1] == ' ' || text[contentEnd - 1] == '\t')) contentEnd--;
            builder.Append(text, i, contentEnd - i);
            if (end < text.Length)
            {
                if (text[end] == '\r' && end + 1 < text.Length && text[end + 1] == '\n') { builder.Append("\r\n"); i = end + 2; }
                else { builder.Append(text[end]); i = end + 1; }
            }
            else i = end;
        }
        return builder.ToString();
    }
    private static void TrimTrailingWhitespace(DocumentBuffer buffer)
    {
        var text = buffer.Document.Text;
        var trimmed = TrimEnds(text);
        if (trimmed != text) buffer.Document.Replace(0, text.Length, trimmed);
    }
    private static string[] DroppedPaths(DragEventArgs e)
    {
        var paths = new List<string>();
        if (e.DataTransfer is { } transfer)
            foreach (var item in transfer.Items)
                if (item.TryGetRaw(DataFormat.File) is IStorageItem storage && storage.TryGetLocalPath() is { } path) paths.Add(path);
        return [.. paths];
    }
    private void OnDragOver(object? sender, DragEventArgs e) { e.DragEffects = DroppedPaths(e).Length > 0 ? DragDropEffects.Copy : DragDropEffects.None; e.Handled = true; }
    private async void OnDrop(object? sender, DragEventArgs e)
    {
        var dropped = DroppedPaths(e);
        if (dropped.Length == 0) return;
        e.Handled = true;
        await FileAction(async () =>
        {
            foreach (var path in dropped)
            {
                if (Directory.Exists(path)) await OpenFolderPathAsync(path);
                else if (File.Exists(path)) await OpenPathAsync(path);
            }
        });
    }
    private async void SaveAllDocuments(object? sender, RoutedEventArgs e) => await FileAction(async () =>
    {
        var pending = ViewModel.AllBuffers.Where(b => b.IsModified).ToArray();
        if (pending.Length == 0) { Status.Text = "Brak niezapisanych zmian."; return; }
        var saved = 0; var failed = 0;
        foreach (var buffer in pending)
        {
            try { if (await SaveAsync(buffer)) saved++; else failed++; }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException or InvalidOperationException or NotSupportedException or System.Text.DecoderFallbackException or System.Text.EncoderFallbackException) { failed++; }
        }
        Status.Text = failed == 0 ? $"Zapisano wszystkie dokumenty: {saved}" : $"Zapisano: {saved}, nie zapisano: {failed}";
    });
    private async Task<bool> ProtectAsync(DocumentBuffer buffer, bool recordDiscard = false)
    {
        if (!buffer.IsModified && buffer.ExternalMessage is null) return true;
        var choice = await ChooseAsync("Niezapisane zmiany", $"{(buffer.ExternalMessage is { } external ? external + "\n\n" : "")}Zapisać zmiany w dokumencie „{buffer.Title.TrimEnd(' ', '•')}”?", "Zapisz", "Nie zapisuj", "Anuluj");
        if (choice == 1 && recordDiscard) discardedAtExit.Add(buffer);
        return choice == 1 || (choice == 0 && await SaveAsync(buffer));
    }
    private async Task CloseWorkspaceAsync(HomeWorkspaceViewModel workspace)
    {
        // Closing the final tab closes the application; OnClosing owns the one discard/save prompt.
        if (ViewModel.Workspaces.Count == 1 && ViewModel.Workspaces.Contains(workspace))
        {
            if (ioBusy) Dispatcher.UIThread.Post(Close);
            else Close();
            return;
        }
        foreach (var buffer in workspace.AllBuffers.ToArray())
            if (!ViewModel.IsShared(buffer, workspace) && !await ProtectAsync(buffer)) return;
        ViewModel.CloseWorkspaceCommand.Execute(workspace);
        ScheduleEnsureActiveTabVisible();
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
        Grid.SetRow(buttons, 1); layout.Children.Add(buttons); SetDialogBody(dialog, layout);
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
    private static Avalonia.Controls.Shapes.Path MenuIcon(string glyph) => new()
    {
        Classes = { "noteixIcon" },
        Data = Avalonia.Media.Geometry.Parse(glyph),
        Width = 14,
        Height = 14,
        VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
    };
    /// <summary>Builds the tool bar menu; kept separate from opening it so the icons and labels stay testable.</summary>
    public ContextMenu BuildEditorMenu()
    {
        var resources = (ResourceDictionary)Resources.ThemeDictionaries[ActualThemeVariant]!;
        var menu = new ContextMenu
        {
            Classes = { "appMenuFlyout" },
            Width = 434,
            CornerRadius = new CornerRadius(0),
            BorderThickness = new Thickness(0),
            Background = (Avalonia.Media.IBrush)resources["TabSurface"]!,
            BorderBrush = (Avalonia.Media.IBrush)resources["WindowFrame"]!,
            Foreground = (Avalonia.Media.IBrush)resources["Ink"]!
        };
        void Add(string label, string glyph, Action action)
        {
            var item = new MenuItem { Header = label, Icon = MenuIcon(glyph) };
            // The panel is hosted in our own popup instead of ContextMenu.Open, so the menu cannot
            // close itself on click; close the host first, like a native menu does.
            item.Click += (_, _) => { CloseAppMenu(); action(); };
            menu.Items.Add(item);
        }
        var mutedBrush = (Avalonia.Media.IBrush)resources["MutedInk"]!;
        var hairlineBrush = (Avalonia.Media.IBrush)resources["Hairline"]!;
        void Section(string title)
        {
            var label = new TextBlock
            {
                Text = title.ToUpperInvariant(), FontSize = 9, FontWeight = Avalonia.Media.FontWeight.SemiBold,
                Foreground = mutedBrush, LetterSpacing = 0.6, VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
            };
            var line = new Border
            {
                Height = 1, Background = hairlineBrush, Margin = new Thickness(8, 0, 0, 0),
                VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch
            };
            var header = new Grid { ColumnDefinitions = new ColumnDefinitions("Auto,*"), HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch, Margin = new Thickness(-28, 0, -38, 0) };
            header.Children.Add(label); Grid.SetColumn(line, 1); header.Children.Add(line);
            menu.Items.Add(new MenuItem { Header = header, Classes = { "menuSection" }, IsEnabled = false, Focusable = false, IsHitTestVisible = false, MinHeight = 24 });
        }
        Section("Plik");
        Add("Otwórz folder…", "M 3,9.2 L 3,5.5 Q 3,3.2 5.3,3.2 L 11,3.2 Q 12.2,3.2 12.8,4 L 14.8,6.2 L 25.5,6.2 Q 28.2,6.2 28.2,8.8 L 28.2,24.6 Q 28.2,27.4 25.4,27.4 L 5.8,27.4 Q 3,27.4 3,24.6 Z M 3.5,10.6 L 27.7,10.6", () => OpenFolder(this, new RoutedEventArgs()));
        Add("Zapisz wszystkie (Ctrl+Alt+S)", "M 7,3 L 15.5,3 Q 16.5,3 17.2,3.7 L 20.3,6.8 Q 21,7.5 21,8.5 L 21,16.5 Q 21,18.5 19,18.5 L 7,18.5 Q 5,18.5 5,16.5 L 5,5 Q 5,3 7,3 Z M 8.5,3.2 L 8.5,7.5 Q 8.5,8.5 9.5,8.5 L 14.5,8.5 Q 15.5,8.5 15.5,7.5 L 15.5,3.2 M 5.2,6.5 Q 3.5,6.5 3.5,8.2 L 3.5,18.8 Q 3.5,20.8 5.5,20.8 L 16,20.8 Q 17.8,20.8 17.8,19", () => SaveAllDocuments(this, new RoutedEventArgs()));
        Section("Widok");
        Add("Pokaż/ukryj pliki projektu", "M 5,3 L 19,3 Q 21.5,3 21.5,5.5 L 21.5,18.5 Q 21.5,21 19,21 L 5,21 Q 2.5,21 2.5,18.5 L 2.5,5.5 Q 2.5,3 5,3 Z M 8.5,3.5 L 8.5,20.5", () => { if (ViewModel.SelectedWorkspace is { } workspace) workspace.SidebarVisible = !workspace.SidebarVisible; });
        Add("Porównaj dwa dokumenty…", CompareGlyph, () => ChooseComparison(this, new RoutedEventArgs()));
        Add("Podziel edytor / jeden panel", "M 4.5,3 L 19.5,3 Q 21.5,3 21.5,5 L 21.5,19 Q 21.5,21 19.5,21 L 4.5,21 Q 2.5,21 2.5,19 L 2.5,5 Q 2.5,3 4.5,3 Z M 12,3.4 L 12,20.6", () => ToggleSplit(this, new RoutedEventArgs()));
        Add("Podziel edytor poziomo", "M 5,3 L 19,3 Q 20.6,3 20.6,4.6 L 20.6,7.4 Q 20.6,9 19,9 L 5,9 Q 3.4,9 3.4,7.4 L 3.4,4.6 Q 3.4,3 5,3 Z M 5,11.6 L 19,11.6 Q 20.6,11.6 20.6,13.2 L 20.6,16.4 Q 20.6,18 19,18 L 5,18 Q 3.4,18 3.4,16.4 L 3.4,13.2 Q 3.4,11.6 5,11.6 Z", () => SetSplitOrientation(SplitOrientation.Horizontal));
        Add("Podziel edytor pionowo", "M 5,3 L 9.4,3 Q 11,3 11,4.6 L 11,16.4 Q 11,18 9.4,18 L 5,18 Q 3.4,18 3.4,16.4 L 3.4,4.6 Q 3.4,3 5,3 Z M 14.6,3 L 19,3 Q 20.6,3 20.6,4.6 L 20.6,16.4 Q 20.6,18 19,18 L 14.6,18 Q 13,18 13,16.4 L 13,4.6 Q 13,3 14.6,3 Z", () => SetSplitOrientation(SplitOrientation.Vertical));
        Add("Synchronizacja przewijania — włącz/wyłącz", "M 8,4.5 Q 8,12 8,19.5 M 4.5,7.8 Q 6.2,5.5 8,4 Q 9.8,5.5 11.5,7.8 M 16,19.5 Q 16,12 16,4.5 M 12.5,16.2 Q 14.2,18.5 16,20 Q 17.8,18.5 19.5,16.2", () => ToggleScrollSync(this, new RoutedEventArgs()));
        Section("Dokumenty");
        var documents = new MenuItem { Header = "Dokumenty w tej karcie", Icon = MenuIcon("M 7.2,3 L 15.2,3 Q 16,3 16.5,3.5 L 19.2,6.2 Q 19.8,6.8 19.8,7.6 L 19.8,16.2 Q 19.8,18 18,18 L 7.2,18 Q 5.4,18 5.4,16.2 L 5.4,4.8 Q 5.4,3 7.2,3 Z M 15,3.2 L 15,6 Q 15,7 16,7 L 19,7 M 4.2,6.2 Q 2.5,6.2 2.5,8 L 2.5,19.2 Q 2.5,21 4.3,21 L 14,21 Q 15.5,21 15.8,19.5") };
        foreach (var buffer in ViewModel.SelectedWorkspace?.AllBuffers ?? [])
        {
            var item = new MenuItem { Header = buffer.Title, Icon = MenuIcon("M 5.2,1.8 L 11.2,1.8 Q 12.2,1.8 12.8,2.5 L 15.7,5.4 Q 16.2,5.9 16.2,6.8 L 16.2,17.8 Q 16.2,19.2 14.8,19.2 L 5.2,19.2 Q 3.8,19.2 3.8,17.8 L 3.8,3.2 Q 3.8,1.8 5.2,1.8 Z M 11.2,2 L 11.2,6.2 Q 11.2,7.4 12.4,7.4 L 16,7.4 M 7,11.5 L 13,11.5 M 7,14.5 L 11.5,14.5") };
            item.Click += (_, _) => { CloseAppMenu(); if (!ioBusy) ViewModel.SelectedWorkspace?.Navigate(buffer); };
            documents.Items.Add(item);
        }
        menu.Items.Add(documents);
        Section("Edytor");
        Add("Szukaj w plikach… (Ctrl+Shift+F)", "M 16.5,10 A 7,7 0 1 1 2.5,10 A 7,7 0 1 1 16.5,10 M 14.2,14.2 Q 17.8,17.8 21,21", () => OpenProjectSearch());
        Add("Przejdź do wiersza… (Ctrl+G)", "M 3,4 Q 3,10.5 3,17 M 7,10.5 Q 12.5,10.5 18,10.5 M 14.5,6.2 Q 17,8.5 18.8,10.5 Q 17,12.7 14.5,14.8", () => _ = GoToLineAsync());
        Add("Powiększ (Ctrl++)", "M 16.5,9 A 7,7 0 1 1 2.5,9 A 7,7 0 1 1 16.5,9 M 14.2,13.2 Q 17.8,17 21,20 M 6.5,9 L 12.5,9 M 9.5,6 L 9.5,12", () => ActiveView.ChangeZoom(10));
        Add("Pomniejsz (Ctrl+-)", "M 16.5,9 A 7,7 0 1 1 2.5,9 A 7,7 0 1 1 16.5,9 M 14.2,13.2 Q 17.8,17 21,20 M 6.5,9 L 12.5,9", () => ActiveView.ChangeZoom(-10));
        return menu;
    }

    private Grid BuildEditorMenuHeader()
    {
        var resources = (ResourceDictionary)Resources.ThemeDictionaries[ActualThemeVariant]!;
        var iconBrush = (Avalonia.Media.IBrush)resources["IconInk"]!;
        // The menu header uses a plain text close action: the X and the label share one hit area,
        // with no hover fill; hovering only adds a soft shadow to the glyph and the text.
        var header = new Grid { Classes = { "appMenuHeader" }, ColumnDefinitions = new ColumnDefinitions("*,Auto,Auto"), Height = 48 };
        var accentBrush = (Avalonia.Media.IBrush)resources["AccentInk"]!;
        var closeGlyph = new Avalonia.Controls.Shapes.Path
        {
            Classes = { "menuCloseGlyph" },
            Data = Avalonia.Media.Geometry.Parse("M 2,2 Q 7,7 12,12 M 12,2 Q 7,7 2,12"),
            Width = 14, Height = 14, Stretch = Avalonia.Media.Stretch.Uniform,
            Stroke = accentBrush, StrokeThickness = 1.8,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };
        var closeLabel = new TextBlock
        {
            Classes = { "menuCloseLabel" },
            Text = "Zamknij menu",
            Foreground = accentBrush,
            FontSize = 12,
            FontWeight = Avalonia.Media.FontWeight.SemiBold,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center
        };
        // Reuse the exact 44 × 22 header slot geometry of the title-bar logo button so the X
        // shares its centre at fractional DPI (including 150% scaling) instead of relying on padding.
        var iconSlot = new Grid
        {
            Width = 22, Height = 22,
            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Children = { closeGlyph }
        };
        closeGlyph.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
        closeGlyph.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        var closeContent = new Grid
        {
            ColumnDefinitions = new ColumnDefinitions("44,Auto"),
            VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center,
            Children = { iconSlot, closeLabel }
        };
        Grid.SetColumn(closeLabel, 1);
        var appButton = new Button { Classes = { "appMenuClose" }, Content = closeContent };
        ToolTip.SetTip(appButton, "Zamknij menu"); Avalonia.Automation.AutomationProperties.SetName(appButton, "Zamknij menu");
        appButton.PointerEntered += (_, _) =>
        {
            closeGlyph.Effect = new Avalonia.Media.DropShadowEffect { OffsetX = 0, OffsetY = 1, BlurRadius = 3, Color = Avalonia.Media.Color.Parse("#55000000") };
            closeLabel.Effect = new Avalonia.Media.DropShadowEffect { OffsetX = 0, OffsetY = 1, BlurRadius = 3, Color = Avalonia.Media.Color.Parse("#55000000") };
        };
        appButton.PointerExited += (_, _) => { closeGlyph.Effect = null; closeLabel.Effect = null; };
        appButton.Click += (_, _) => CloseAppMenu();
        Button Quick(string glyph, string tip, Action action)
        {
            var path = MenuIcon(glyph); path.Width = 16; path.Height = 16; path.Stroke = iconBrush; path.StrokeThickness = 1.5;
            var button = new Button { Classes = { "menuQuick" }, Content = path };
            ToolTip.SetTip(button, tip); Avalonia.Automation.AutomationProperties.SetName(button, tip);
            button.Click += (_, _) => { CloseAppMenu(); action(); };
            return button;
        }
        var about = Quick("M 10,2.2 A 7.8,7.8 0 1 0 10,17.8 A 7.8,7.8 0 1 0 10,2.2 M 10,9 Q 10,11.4 10,13.8 M 10,5.4 Q 10,5.8 10,6.2", "O aplikacji", () => ShowAbout(this, new RoutedEventArgs()));
        var settings = Quick("M 3,6.2 Q 10,6 17,6.2 M 3,13.8 Q 10,13.6 17,13.8 M 7,3 Q 7,6 7,9 M 13,11 Q 13,14 13,17", "Ustawienia", () => ShowSettings(this, new RoutedEventArgs()));
        about.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center; settings.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Center;
        Grid.SetColumn(about, 1); Grid.SetColumn(settings, 2);
        header.Children.Add(appButton); header.Children.Add(about); header.Children.Add(settings);
        return header;
    }

    private Popup? appMenuPopup;
    private Border? appMenuPanel;
    private Border? appMenuFrame;
    private ContextMenu? appMenu;
    // Light dismiss closes the popup on the press, but the same press still raises Click on the button.
    // Without this guard the menu would close and immediately reopen, so the button never felt like a toggle.
    private long menuClosedAt;
    private const int MenuReopenGuardMs = 600;

    private void CloseAppMenu()
    {
        appMenuPopup?.Close();
        // Closing from the menu header or an item is an explicit action; allow immediate reopening.
        menuClosedAt = 0;
    }

    // Clicking the application button again closes the menu, like the File button in Office.
    private void ShowEditorMenu(object? sender, RoutedEventArgs e)
    {
        if (appMenuPopup is { IsOpen: true }) { CloseAppMenu(); return; }
        if (Environment.TickCount64 - menuClosedAt < MenuReopenGuardMs) return;
        if (sender is not Button owner) return;

        var menu = BuildEditorMenu();
        var header = BuildEditorMenuHeader();
        var grid = new Grid { RowDefinitions = new RowDefinitions("Auto,*") };
        grid.Children.Add(header); Grid.SetRow(menu, 1); grid.Children.Add(menu);
        var panel = new Border { Classes = { "appMenuPanel" }, Width = 434, Child = grid };
        var frame = new Border { Classes = { "appMenuFrame" }, Width = 434, IsHitTestVisible = false };
        var root = new Grid { Width = 434 };
        root.Children.Add(panel); root.Children.Add(frame);
        var popup = new Popup
        {
            // Hosting the menu in the window's overlay layer keeps it in the window's coordinate space.
            ShouldUseOverlayLayer = true,
            IsLightDismissEnabled = true,
            OverlayDismissEventPassThrough = true,
            PlacementTarget = owner,
            Placement = PlacementMode.BottomEdgeAlignedLeft,
            PlacementConstraintAdjustment = PopupPositionerConstraintAdjustment.None,
            HorizontalOffset = -(owner.TranslatePoint(default, this)?.X ?? 0),
            // Start at the window's top-left corner and cover the title bar; the header repeats the app button.
            VerticalOffset = -Math.Max(1, (owner.TranslatePoint(default, this)?.Y ?? 0) + owner.Bounds.Height),
            Child = root
        };

        void Fit()
        {
            var height = Math.Max(140, Bounds.Height);
            popup.MaxHeight = height; panel.MaxHeight = height; root.MaxHeight = height;
            menu.MaxHeight = Math.Max(100, height - 48);
        }
        void OnWindowSizeChanged(object? _, SizeChangedEventArgs args) { if (popup.IsOpen) Fit(); }

        Fit();
        popup.Opened += (_, _) => { Fit(); menu.Focus(); };
        popup.Closed += (_, _) =>
        {
            menuClosedAt = Environment.TickCount64;
            owner.Classes.Remove("open");
            SizeChanged -= OnWindowSizeChanged;
            ((ISetLogicalParent)popup).SetParent(null);
            if (ReferenceEquals(appMenuPopup, popup)) { appMenuPopup = null; appMenu = null; appMenuPanel = null; appMenuFrame = null; }
        };
        SizeChanged += OnWindowSizeChanged;
        // The panel is a ContextMenu that was never opened as a popup, so its own Escape handling has
        // nothing to close; close the hosting popup before the menu's key handler runs.
        menu.AddHandler(InputElement.KeyDownEvent, OnAppMenuKeyDown, RoutingStrategies.Tunnel);
        // The same logical parent ContextMenu.Open uses, so the window's styles and palette reach the
        // items even though they live in the overlay layer.
        ((ISetLogicalParent)popup).SetParent(owner);
        owner.Classes.Add("open");
        appMenuPopup = popup;
        appMenu = menu;
        appMenuPanel = panel;
        appMenuFrame = frame;
        popup.Open();
    }

    private void OnAppMenuKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key != Key.Escape) return;
        // Let the menu close an open submenu first; the next Escape closes the whole menu.
        if (appMenu?.Items.OfType<MenuItem>().Any(item => item.IsSubMenuOpen) == true) return;
        CloseAppMenu();
        e.Handled = true;
    }
    private async Task GoToLineAsync()
    {
        var dialog = CreateDialog("Przejdź do wiersza", 340, 180);
        var line = new NumericUpDown { Minimum = 1, Maximum = ActiveView.Editor.Document.LineCount, Value = ActiveView.Editor.TextArea.Caret.Line };
        var go = new Button { Content = "Przejdź" }; go.Click += (_, _) => { ActiveView.Editor.ScrollToLine((int)(line.Value ?? 1)); ActiveView.Editor.TextArea.Caret.Line = (int)(line.Value ?? 1); dialog.Close(); ActiveView.Editor.Focus(); };
        SetDialogBody(dialog, new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 12, Children = { line, go } }); await dialog.ShowDialog(this);
    }
    private async Task ChooseFontAsync()
    {
        var dialog = CreateDialog("Czcionka edytora", 380, 230);
        var family = new TextBox { Text = ActiveView.Editor.FontFamily.Name, Watermark = "Nazwa czcionki" };
        var size = new NumericUpDown { Minimum = 8, Maximum = 40, Value = (decimal)ActiveView.Editor.FontSize };
        var apply = new Button { Content = "Zastosuj" }; apply.Click += (_, _) => { if (!string.IsNullOrWhiteSpace(family.Text)) ActiveView.SetFont(family.Text, (double)(size.Value ?? 14)); dialog.Close(); };
        SetDialogBody(dialog, new StackPanel { Margin = new Avalonia.Thickness(20), Spacing = 12, Children = { family, size, apply } }); await dialog.ShowDialog(this);
    }
}
