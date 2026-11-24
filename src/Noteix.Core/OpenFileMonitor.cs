namespace Noteix.Core;

public sealed class OpenFileMonitor : IDisposable
{
    private readonly object gate = new();
    private readonly Dictionary<string, FileSystemWatcher> watchers = new(StringComparer.OrdinalIgnoreCase);
    private HashSet<string> paths = new(StringComparer.OrdinalIgnoreCase);
    public event Action? Changed;
    public void Watch(IEnumerable<string> files)
    {
        lock (gate)
        {
            paths = files.Select(Path.GetFullPath).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var directories = paths.Select(Path.GetDirectoryName).OfType<string>().Where(Directory.Exists).ToHashSet(StringComparer.OrdinalIgnoreCase);
            foreach (var old in watchers.Keys.Where(d => !directories.Contains(d)).ToArray()) { watchers[old].Dispose(); watchers.Remove(old); }
            foreach (var directory in directories.Where(d => !watchers.ContainsKey(d)))
            {
                try
                {
                    var watcher = new FileSystemWatcher(directory) { NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size, IncludeSubdirectories = false };
                    watcher.Changed += OnChanged; watcher.Created += OnChanged; watcher.Deleted += OnChanged;
                    watcher.Renamed += (_, e) => { if (Relevant(e.OldFullPath) || Relevant(e.FullPath)) Changed?.Invoke(); };
                    watcher.Error += (_, _) => Changed?.Invoke(); watcher.EnableRaisingEvents = true; watchers[directory] = watcher;
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException) { }
            }
        }
    }
    private bool Relevant(string path) { lock (gate) return paths.Contains(path); }
    private void OnChanged(object sender, FileSystemEventArgs e) { if (Relevant(e.FullPath)) Changed?.Invoke(); }
    public void Dispose()
    {
        FileSystemWatcher[] old; lock (gate) { old = watchers.Values.ToArray(); watchers.Clear(); paths.Clear(); }
        foreach (var watcher in old) watcher.Dispose();
    }
}
