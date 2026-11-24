using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Noteix.Core;

public sealed record SessionDocument(string Id, string? Path, string? Text, string? SavedText, TextEncoding Encoding, TextEncoding SavedEncoding, string? Fingerprint, bool IsGuessed);
public sealed record SessionView(string DocumentId, int Caret, int SelectionStart, int SelectionLength, double Horizontal, double Vertical);
public sealed record SessionPanel(string? DocumentId, SessionView[] Positions, string[] History, int HistoryIndex);
public sealed record SessionWorkspace(string? FolderPath, string[] Documents, SessionPanel Left, SessionPanel Right, bool Split, bool RightActive, bool SyncScroll, bool Compare, bool SidebarVisible, double SidebarWidth, double LeftWidth, double RightWidth);
public sealed record SessionState(int Version, DateTimeOffset SavedAt, bool CleanExit, int SelectedWorkspace, SessionDocument[] Documents, SessionWorkspace[] Workspaces, double Width = 900, double Height = 700, bool Maximized = false);
public sealed record SessionCandidate(string FilePath, SessionState State, bool FromBackup);

public sealed class SessionStore : IDisposable
{
    public const int MaximumBytes = 64 * 1024 * 1024;
    private static readonly JsonSerializerOptions Options = new() { Converters = { new JsonStringEnumConverter() } };
    private sealed record Envelope(string Checksum, SessionState Data);
    private readonly string root;
    private readonly FileStream lease;
    private readonly SemaphoreSlim writes = new(1);
    public string CurrentPath { get; }
    public int UnreadableSnapshots { get; private set; }
    public SessionStore(string directory)
    {
        root = Path.GetFullPath(directory); Directory.CreateDirectory(root);
        CurrentPath = Path.Combine(root, Guid.NewGuid().ToString("N") + ".json");
        lease = new FileStream(CurrentPath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }
    public async Task SaveAsync(SessionState state)
    {
        await writes.WaitAsync().ConfigureAwait(false);
        var temporary = CurrentPath + ".tmp";
        try
        {
            if (state.Documents.Length > 2000 || state.Workspaces.Length > 200) throw new IOException("Sesja przekracza limit 200 kart lub 2000 dokumentów. Poprzednia poprawna kopia została zachowana.");
            var payload = JsonSerializer.SerializeToUtf8Bytes(state, Options);
            if (payload.Length > MaximumBytes) throw new IOException("Kopia sesji przekracza 64 MB. Zapisz duże dokumenty na dysk, aby wznowić kopie odzyskiwania.");
            var bytes = JsonSerializer.SerializeToUtf8Bytes(new Envelope(Convert.ToHexString(SHA256.HashData(payload)), state), Options);
            if (bytes.Length > MaximumBytes) throw new IOException("Kopia sesji przekracza 64 MB.");
            await using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None, 81920, FileOptions.Asynchronous | FileOptions.WriteThrough))
            { await stream.WriteAsync(bytes).ConfigureAwait(false); await stream.FlushAsync().ConfigureAwait(false); stream.Flush(true); }
            if (File.Exists(CurrentPath)) File.Replace(temporary, CurrentPath, CurrentPath + ".bak"); else File.Move(temporary, CurrentPath);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); writes.Release(); }
    }
    public IReadOnlyList<SessionCandidate> Candidates()
    {
        UnreadableSnapshots = 0;
        var result = new List<SessionCandidate>();
        foreach (var file in Directory.EnumerateFiles(root, "*.json"))
        {
            if (file == CurrentPath || !Guid.TryParseExact(Path.GetFileNameWithoutExtension(file), "N", out _)) continue;
            try
            {
                using var check = new FileStream(file + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
                var state = Read(file); var backup = false;
                if (state is null) { state = Read(file + ".bak"); backup = state is not null; }
                if (state is not null) result.Add(new(file, state, backup)); else UnreadableSnapshots++;
            }
            catch (IOException) { } catch (UnauthorizedAccessException) { }
        }
        return result.OrderByDescending(s => s.State.SavedAt).ToArray();
    }
    public static SessionState? Read(string path)
    {
        try
        {
            var info = new FileInfo(path); if (!info.Exists || info.Length > MaximumBytes) return null;
            var value = JsonSerializer.Deserialize<Envelope>(File.ReadAllBytes(path), Options);
            if (value?.Data is not { Version: 1, Documents: not null, Workspaces: not null } data || data.Documents.Length > 2000 || data.Workspaces.Length > 200) return null;
            if (value.Checksum != Convert.ToHexString(SHA256.HashData(JsonSerializer.SerializeToUtf8Bytes(data, Options)))) return null;
            var ids = new HashSet<string>();
            foreach (var doc in data.Documents)
                if (doc is null || !Guid.TryParse(doc.Id, out _) || !ids.Add(doc.Id) || !Enum.IsDefined(doc.Encoding) || !Enum.IsDefined(doc.SavedEncoding) || (doc.Path is not null && !Path.IsPathFullyQualified(doc.Path))) return null;
            foreach (var workspace in data.Workspaces)
                if (workspace is null || workspace.Documents is null || workspace.Left is null || workspace.Right is null || workspace.Left.Positions is null || workspace.Right.Positions is null || workspace.Left.History is null || workspace.Right.History is null || workspace.Left.Positions.Any(v => v is null) || workspace.Right.Positions.Any(v => v is null)) return null;
            return data;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException or ArgumentException or NotSupportedException) { return null; }
    }
    public void Archive(SessionCandidate candidate)
    {
        if (Path.GetDirectoryName(Path.GetFullPath(candidate.FilePath)) != root) throw new ArgumentException("Nieprawidłowa ścieżka sesji.");
        using var check = new FileStream(candidate.FilePath + ".lock", FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var directory = Path.Combine(root, "archive"); Directory.CreateDirectory(directory);
        if (File.Exists(candidate.FilePath)) File.Move(candidate.FilePath, Path.Combine(directory, Path.GetFileName(candidate.FilePath)), true);
        if (File.Exists(candidate.FilePath + ".bak")) File.Move(candidate.FilePath + ".bak", Path.Combine(directory, Path.GetFileName(candidate.FilePath) + ".bak"), true);
    }
    public void Dispose() => lease.Dispose();
}
