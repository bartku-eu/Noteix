using System.Collections.Specialized;
using System.ComponentModel;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Noteix.Core;
using Noteix.Editor;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private SessionStore? sessions;
    private readonly OpenFileMonitor fileMonitor = new();
    private readonly DispatcherTimer checkpointTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private readonly DispatcherTimer monitorTimer = new() { Interval = TimeSpan.FromSeconds(5) };
    private readonly DispatcherTimer monitorDebounce = new() { Interval = TimeSpan.FromMilliseconds(350) };
    private MainWindowViewModel? lifetimeModel;
    private readonly HashSet<HomeWorkspaceViewModel> lifetimeWorkspaces = [];
    private readonly HashSet<DocumentBuffer> lifetimeBuffers = [];
    private readonly Dictionary<DocumentBuffer, (string Path, long Length, long Ticks)> stamps = [];
    private bool lifetimeReady, restoring, stopped, sessionDirty = true, checkpointRunning, checkingFiles;
    private string recoveryNotice = "";
    private readonly HashSet<DocumentBuffer> discardedAtExit = [];
    public IReadOnlyList<string> StartupPaths { get; set; } = [];
    public bool SkipSessionRestoreOnStartup { get; set; }
    public string? CurrentSessionPath => sessions?.CurrentPath;
    public Task StartupWork { get; private set; } = Task.CompletedTask;
    public Task SessionSaveWork { get; private set; } = Task.CompletedTask;
    private void InitializeLifetime()
    {
        DataContextChanged += (_, _) => BindLifetimeModel();
        Opened += (_, _) => StartupWork = StartLifetimeAsync();
        Activated += (_, _) => { if (lifetimeReady && !restoring) monitorDebounce.Start(); };
        Closed += (_, _) => StopLifetime();
        foreach (var pane in new[] { DocumentView, RightDocumentView })
        {
            pane.Editor.TextArea.Caret.PositionChanged += (_, _) => MarkSessionDirty();
            pane.Editor.TextArea.TextView.ScrollOffsetChanged += (_, _) => MarkSessionDirty();
        }
        checkpointTimer.Tick += (_, _) => { if (sessionDirty && !ioBusy && !restoring && !checkpointRunning) SessionSaveWork = CheckpointAsync(); };
        monitorTimer.Tick += async (_, _) => await RefreshExternalFilesAsync(false);
        monitorDebounce.Tick += async (_, _) => { monitorDebounce.Stop(); await RefreshExternalFilesAsync(); };
        fileMonitor.Changed += () => Dispatcher.UIThread.Post(() => { if (!stopped) { monitorDebounce.Stop(); monitorDebounce.Start(); } });
    }
    private async Task StartLifetimeAsync()
    {
        if (stopped || lifetimeReady) return;
        lifetimeReady = true;
        try
        {
            sessions = new SessionStore(Path.Combine(settingsStore.DirectoryPath, "sessions"));
            if (!SkipSessionRestoreOnStartup) await RestorePreviousSessionAsync(false);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { recoveryNotice = "Nie działa zapis sesji: " + ex.Message; }
        if (stopped) return;
        RefreshServices(); checkpointTimer.Start(); monitorTimer.Start(); UpdateFileNotice();
        foreach (var path in StartupPaths) await OpenArgumentAsync(path);
    }
    private void BindLifetimeModel()
    {
        if (lifetimeModel is not null) { lifetimeModel.Workspaces.CollectionChanged -= WorkspacesChanged; lifetimeModel.PropertyChanged -= LifetimeModelChanged; }
        foreach (var workspace in lifetimeWorkspaces) workspace.PropertyChanged -= LifetimeWorkspaceChanged; lifetimeWorkspaces.Clear();
        lifetimeModel = DataContext as MainWindowViewModel;
        if (lifetimeModel is not null) { lifetimeModel.Workspaces.CollectionChanged += WorkspacesChanged; lifetimeModel.PropertyChanged += LifetimeModelChanged; }
        RefreshServices();
    }
    private void WorkspacesChanged(object? sender, NotifyCollectionChangedEventArgs e) { RefreshServices(); MarkSessionDirty(); }
    private void LifetimeModelChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName == nameof(MainWindowViewModel.SelectedWorkspace)) { RefreshServices(); MarkSessionDirty(); } }
    private void LifetimeWorkspaceChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(HomeWorkspaceViewModel.Buffer) or nameof(HomeWorkspaceViewModel.FolderPath) or nameof(HomeWorkspaceViewModel.IsSplit)) RefreshServices(); MarkSessionDirty(); }
    private void LifetimeBufferChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(DocumentBuffer.Path) or nameof(DocumentBuffer.ExternalMessage)) RefreshServices(); MarkSessionDirty(); }
    private void LifetimeTextChanged(object? sender, EventArgs e) => MarkSessionDirty();
    private void MarkSessionDirty() { if (!stopped && !restoring) sessionDirty = true; }
    private void RefreshServices()
    {
        if (lifetimeModel is null || stopped) return;
        foreach (var old in lifetimeWorkspaces.Where(w => !lifetimeModel.Workspaces.Contains(w)).ToArray()) { old.PropertyChanged -= LifetimeWorkspaceChanged; lifetimeWorkspaces.Remove(old); }
        foreach (var workspace in lifetimeModel.Workspaces) if (lifetimeWorkspaces.Add(workspace)) workspace.PropertyChanged += LifetimeWorkspaceChanged;
        var buffers = lifetimeModel.AllBuffers.ToHashSet();
        foreach (var old in lifetimeBuffers.Where(b => !buffers.Contains(b)).ToArray()) { old.PropertyChanged -= LifetimeBufferChanged; old.Document.TextChanged -= LifetimeTextChanged; lifetimeBuffers.Remove(old); stamps.Remove(old); }
        foreach (var buffer in buffers) if (lifetimeBuffers.Add(buffer)) { buffer.PropertyChanged += LifetimeBufferChanged; buffer.Document.TextChanged += LifetimeTextChanged; }
        if (lifetimeReady) fileMonitor.Watch(settings.MonitorFiles ? buffers.Select(b => b.Path).OfType<string>() : []);
        UpdateFileNotice();
    }
    private void UpdateFileNotice()
    {
        if (lifetimeModel is null || stopped) return;
        var external = lifetimeModel.SelectedWorkspace?.Buffer?.ExternalMessage;
        lifetimeModel.NotificationText = string.Join(" • ", new[] { recoveryNotice, external }.Where(s => !string.IsNullOrWhiteSpace(s)));
    }
    private SessionState CaptureSession(bool cleanExit)
    {
        DocumentView.SavePosition(); RightDocumentView.SavePosition();
        var buffers = ViewModel.AllBuffers.Where(b => !(cleanExit && discardedAtExit.Contains(b) && b.Path is null)).ToArray();
        var ids = buffers.ToDictionary(b => b, b => b.SessionId);
        SessionPanel Panel(EditorPanel panel) => new(panel.Buffer is { } current && ids.TryGetValue(current, out var id) ? id : null,
            panel.Positions.Where(p => ids.ContainsKey(p.Key)).Select(p => new SessionView(ids[p.Key], p.Value.Caret, p.Value.SelectionStart, p.Value.SelectionLength, p.Value.Horizontal, p.Value.Vertical)).ToArray(),
            panel.History.Where(ids.ContainsKey).Select(b => ids[b]).ToArray(), panel.HistoryIndex);
        var documents = buffers.Select(buffer => buffer.Snapshot(settings.RecoveryEnabled && (!cleanExit || !discardedAtExit.Contains(buffer)) && ((!cleanExit && (buffer.IsModified || buffer.Path is null)) || buffer.ExternalMessage is not null))).ToArray();
        var workspaces = ViewModel.Workspaces.Select(w => new SessionWorkspace(w.FolderPath, w.AllBuffers.Where(ids.ContainsKey).Select(b => ids[b]).ToArray(), Panel(w.LeftPanel), Panel(w.RightPanel), w.IsSplit, w.RightActive, w.SynchronizeScrolling, w.ComparisonEnabled, w.SidebarVisible, w.SidebarSize.Value > 0 ? w.SidebarSize.Value : 220, w.LeftSize.Value, w.RightSize.Value > 0 ? w.RightSize.Value : 1)).ToArray();
        return new(1, DateTimeOffset.UtcNow, cleanExit, ViewModel.SelectedWorkspace is { } selected ? ViewModel.Workspaces.IndexOf(selected) : 0, documents, workspaces, Width, Height, WindowState == WindowState.Maximized);
    }
    public async Task<bool> CheckpointAsync()
    {
        if (sessions is null || stopped || restoring || checkpointRunning || (!settings.RestoreSession && !settings.RecoveryEnabled)) return false;
        checkpointRunning = true; var snapshot = CaptureSession(false); sessionDirty = false;
        try { await sessions.SaveAsync(snapshot); return true; }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { recoveryNotice = "Nie zapisano kopii odzyskiwania: " + ex.Message; sessionDirty = true; UpdateFileNotice(); return false; }
        finally { checkpointRunning = false; }
    }
    private void FinalizeSessionClose()
    {
        if (sessions is null || stopped || restoring || DataContext is not MainWindowViewModel) return;
        try
        {
            var snapshot = CaptureSession(true);
            if (!settings.RestoreSession) snapshot = snapshot with { Documents = [], Workspaces = [] };
            sessions.SaveAsync(snapshot).GetAwaiter().GetResult();
            foreach (var old in sessions.Candidates().Where(c => c.State.CleanExit).Skip(4)) sessions.Archive(old);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.Json.JsonException) { recoveryNotice = "Nie zapisano końcowej sesji: " + ex.Message; UpdateFileNotice(); }
    }
    private async Task RestorePreviousSessionAsync(bool manual)
    {
        if (sessions is null) return;
        var candidates = sessions.Candidates();
        if (sessions.UnreadableSnapshots > 0) { recoveryNotice = $"Nie można odczytać {sessions.UnreadableSnapshots} kopii sesji. Pliki kopii zostały zachowane."; UpdateFileNotice(); }
        var recoveries = candidates.Where(c => !c.State.CleanExit && c.State.Documents.Any(d => d.Text is not null)).ToArray();
        var candidate = recoveries.FirstOrDefault() ?? candidates.FirstOrDefault();
        if (candidate is null) { if (manual) await ChooseAsync("Przywracanie sesji", "Brak zapisanych sesji do przywrócenia.", "OK"); return; }
        if (!manual && recoveries.Length == 0 && (!settings.RestoreSession || StartupPaths.Count > 0)) return;
        if (manual)
        {
            var available = candidates.Take(6).ToArray();
            var index = await ChooseAsync("Przywróć sesję", "Wybierz sesję. Bieżące dokumenty pozostaną otwarte.", [.. available.Select(c => $"{c.State.SavedAt.LocalDateTime:g} — {c.State.Documents.Length} dokumentów"), "Anuluj"]);
            if (index < 0 || index >= available.Length) return; candidate = available[index];
        }
        else if (recoveries.Length > 0 && await ChooseAsync("Odzyskiwanie dokumentów", $"Znaleziono kopię po nieprawidłowym zamknięciu ({candidate.State.SavedAt.LocalDateTime:g}). Przywrócić dokumenty i niezapisany tekst? Pominięta kopia zostanie zachowana.", "Przywróć", "Pomiń teraz") != 0) return;
        await RestoreSessionAsync(candidate.State);
        if (await CheckpointAsync())
        {
            // Keep incomplete restores available for a later retry.
            if (!restoreHadFailures) { try { sessions.Archive(candidate); } catch (IOException) { } }
        }
    }
    private bool restoreHadFailures;
    public async Task RestoreSessionAsync(SessionState state)
    {
        restoring = true; restoreHadFailures = false;
        var restored = new Dictionary<string, DocumentBuffer>(); var notices = new List<string>();
        var previousHome = ViewModel.Workspaces.Where(w => w.IsHome && !w.AllBuffers.Any()).ToArray();
        try
        {
            foreach (var doc in state.Documents)
            {
                DocumentBuffer? buffer = null;
                if (doc.Path is { } path && ViewModel.Documents.Find(path) is { } existing)
                {
                    if (doc.Text is null || doc.Text == existing.Document.Text) buffer = existing;
                    else { buffer = DocumentBuffer.Recover(doc with { Path = null, Fingerprint = null, SavedText = "" }); buffer.ExternalMessage = "Odzyskano osobny dokument: plik o tej ścieżce jest już otwarty."; }
                }
                else if (doc.Text is not null)
                {
                    buffer = DocumentBuffer.Recover(doc);
                    if (doc.Path is { } source)
                    {
                        try { var diskHash = TextFileStore.Fingerprint(await File.ReadAllBytesAsync(source)); if (diskHash != doc.Fingerprint) buffer.ExternalMessage = "Odzyskano tekst, ale plik na dysku ma inną wersję. Zapisz kopię lub otwórz ponownie."; }
                        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.DecoderFallbackException) { buffer.ExternalMessage = "Odzyskano tekst; oryginalny plik jest niedostępny. Zapisz kopię."; }
                    }
                }
                else if (doc.Path is { } source)
                {
                    try
                    {
                        var bytes = await File.ReadAllBytesAsync(source);
                        var bom = bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }) || bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE }) || bytes.AsSpan().StartsWith(new byte[] { 0xFE, 0xFF });
                        buffer = ViewModel.Documents.Open(new(source, TextCodec.Decode(bytes, bom || doc.IsGuessed ? null : doc.Encoding), TextFileStore.Fingerprint(bytes)));
                    }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.DecoderFallbackException) { restoreHadFailures = true; notices.Add(Path.GetFileName(source)); }
                }
                if (stopped) return;
                if (buffer is null) continue;
                if (buffer.Path is { } restoredPath && ViewModel.Documents.Find(restoredPath) is null) ViewModel.Documents.RegisterSave(buffer, restoredPath);
                restored[doc.Id] = buffer;
            }
            var added = new List<HomeWorkspaceViewModel>();
            foreach (var value in state.Workspaces)
            {
                var workspace = new HomeWorkspaceViewModel();
                if (value.FolderPath is { } folder)
                {
                    try { await workspace.InitializeFolderAsync(folder, ViewModel.Documents); }
                    catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { notices.Add("Folder: " + folder); restoreHadFailures = true; }
                }
                if (stopped) return;
                foreach (var id in value.Documents) if (restored.TryGetValue(id, out var buffer)) workspace.Retain(buffer);
                void RestorePanel(EditorPanel panel, SessionPanel saved)
                {
                    foreach (var view in saved.Positions) if (restored.TryGetValue(view.DocumentId, out var buffer)) panel.Remember(buffer, new(Math.Max(0, view.Caret), Math.Max(0, view.SelectionStart), Math.Max(0, view.SelectionLength), SafeOffset(view.Horizontal), SafeOffset(view.Vertical)));
                    panel.RestoreHistory(saved.History.Where(restored.ContainsKey).Select(id => restored[id]), saved.HistoryIndex);
                    if (saved.DocumentId is { } id && restored.TryGetValue(id, out var selected)) panel.Buffer = selected;
                }
                if (value.Split) workspace.Split();
                RestorePanel(workspace.LeftPanel, value.Left); RestorePanel(workspace.RightPanel, value.Right);
                if (workspace.LeftPanel.Buffer is null) workspace.LeftPanel.Buffer = workspace.AllBuffers.FirstOrDefault();
                workspace.RightActive = value.RightActive && value.Split && workspace.RightPanel.Buffer is not null;
                workspace.SynchronizeScrolling = value.SyncScroll; workspace.ComparisonEnabled = value.Compare && value.Split;
                workspace.SidebarVisible = value.SidebarVisible; workspace.SidebarSize = new(Math.Clamp(SafeOffset(value.SidebarWidth), 120, 360));
                workspace.LeftSize = new(Math.Clamp(SafeOffset(value.LeftWidth), 0.1, 20), GridUnitType.Star);
                if (value.Split) workspace.RightSize = new(Math.Clamp(SafeOffset(value.RightWidth), 0.1, 20), GridUnitType.Star);
                ViewModel.Workspaces.Add(workspace); added.Add(workspace);
            }
            if (added.Count > 0)
            {
                foreach (var home in previousHome) ViewModel.CloseWorkspaceCommand.Execute(home);
                ViewModel.SelectedWorkspace = added[Math.Clamp(state.SelectedWorkspace, 0, added.Count - 1)];
                if (StartupPaths.Count == 0) { Width = Math.Clamp(SafeOffset(state.Width), 480, 2400); Height = Math.Clamp(SafeOffset(state.Height), 360, 1600); FitToScreen(); if (state.Maximized) WindowState = WindowState.Maximized; }
            }
            recoveryNotice = notices.Count > 0 ? "Część sesji jest niedostępna: " + string.Join(", ", notices.Take(3)) : "";
        }
        finally { restoring = false; RefreshServices(); MarkSessionDirty(); UpdateFileNotice(); }
    }
    private static double SafeOffset(double value) => double.IsFinite(value) ? Math.Max(0, value) : 0;
    public async Task RefreshExternalFilesAsync(bool force = true)
    {
        if (!lifetimeReady || stopped || !settings.MonitorFiles || checkingFiles || ioBusy || restoring || lifetimeModel is null) return;
        checkingFiles = true;
        try
        {
            foreach (var buffer in lifetimeModel.AllBuffers.Where(b => b.Path is not null).ToArray())
            {
                if (stopped) break;
                var path = buffer.Path!; var fingerprint = buffer.Fingerprint;
                try
                {
                    var info = new FileInfo(path);
                    if (!info.Exists) { buffer.ExternalMessage = "Plik został usunięty lub przeniesiony poza Noteix. Tekst pozostaje w edytorze; możesz zapisać kopię."; continue; }
                    var stamp = (path, info.Length, info.LastWriteTimeUtc.Ticks);
                    if (!force && stamps.TryGetValue(buffer, out var previous) && previous == stamp) continue;
                    var bytes = await File.ReadAllBytesAsync(path);
                    if (stopped || ioBusy || !lifetimeModel.AllBuffers.Contains(buffer) || buffer.Path != path || buffer.Fingerprint != fingerprint) continue;
                    stamps[buffer] = stamp; var hash = TextFileStore.Fingerprint(bytes);
                    if (hash == fingerprint) { buffer.ExternalMessage = null; continue; }
                    if (buffer.IsModified || !settings.AutoReloadCleanFiles) { buffer.ExternalMessage = "Plik zmienił się poza Noteix. Zachowano tekst w edytorze; zapisz kopię lub otwórz ponownie."; continue; }
                    var bom = bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }) || bytes.AsSpan().StartsWith(new byte[] { 0xFF, 0xFE }) || bytes.AsSpan().StartsWith(new byte[] { 0xFE, 0xFF });
                    var content = TextCodec.Decode(bytes, bom || buffer.IsGuessed ? null : buffer.Encoding);
                    var positions = new[] { DocumentView, RightDocumentView }.Where(p => p.Buffer == buffer).Select(p => (Pane: p, State: new EditorViewState(p.Editor.CaretOffset, p.Editor.SelectionStart, p.Editor.SelectionLength, p.Editor.HorizontalOffset, p.Editor.VerticalOffset))).ToArray();
                    buffer.Reload(new(path, content, hash));
                    foreach (var (pane, state) in positions) pane.Panel?.Restore(buffer, state);
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Text.DecoderFallbackException) { if (!stopped) buffer.ExternalMessage = "Nie można odświeżyć pliku: " + ex.Message; }
            }
            RefreshServices();
        }
        finally { checkingFiles = false; }
    }
    private async void ReloadExternal(object? sender, RoutedEventArgs e) => await FileAction(async () => { if (ViewModel.SelectedWorkspace?.Buffer is { } buffer) await ReopenAsync(buffer.Encoding); });
    private async void SaveExternalCopy(object? sender, RoutedEventArgs e) => await FileAction(async () => { if (ViewModel.SelectedWorkspace?.Buffer is { } buffer) await SaveAsync(buffer, true); });
    private void DismissNotice(object? sender, RoutedEventArgs e) { recoveryNotice = ""; ViewModel.NotificationText = ""; }
    private void StopLifetime()
    {
        stopped = true; checkpointTimer.Stop(); monitorTimer.Stop(); monitorDebounce.Stop(); fileMonitor.Dispose(); sessions?.Dispose();
        if (lifetimeModel is not null) { lifetimeModel.Workspaces.CollectionChanged -= WorkspacesChanged; lifetimeModel.PropertyChanged -= LifetimeModelChanged; }
        foreach (var workspace in lifetimeWorkspaces) workspace.PropertyChanged -= LifetimeWorkspaceChanged; lifetimeWorkspaces.Clear();
        foreach (var buffer in lifetimeBuffers) { buffer.PropertyChanged -= LifetimeBufferChanged; buffer.Document.TextChanged -= LifetimeTextChanged; } lifetimeBuffers.Clear();
    }
}
