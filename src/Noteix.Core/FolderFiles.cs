namespace Noteix.Core;

public sealed record FolderEntry(string Path, string Name, bool IsDirectory);
public sealed record FolderListing(IReadOnlyList<FolderEntry> Entries, IReadOnlyList<string> Errors, bool Truncated = false);
public static class FolderFiles
{
    public static StringComparison PathComparison => OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
    public static bool SamePath(string a, string b) => string.Equals(System.IO.Path.GetFullPath(a).TrimEnd(System.IO.Path.DirectorySeparatorChar), System.IO.Path.GetFullPath(b).TrimEnd(System.IO.Path.DirectorySeparatorChar), PathComparison);
    public static string ValidatePath(string root, string path)
    {
        root = System.IO.Path.GetFullPath(root); path = System.IO.Path.GetFullPath(path);
        var relative = System.IO.Path.GetRelativePath(root, path);
        if (relative == ".." || relative.StartsWith(".." + System.IO.Path.DirectorySeparatorChar) || System.IO.Path.IsPathRooted(relative)) throw new IOException("Ścieżka wychodzi poza otwarty folder.");
        var current = path;
        while (true)
        {
            if ((File.Exists(current) || Directory.Exists(current)) && File.GetAttributes(current).HasFlag(FileAttributes.ReparsePoint)) throw new IOException("Operacje na dowiązaniach nie są obsługiwane.");
            if (SamePath(current, root)) break;
            current = System.IO.Path.GetDirectoryName(current) ?? throw new IOException("Nieprawidłowa ścieżka.");
        }
        return path;
    }
    public static string ChildPath(string root, string parent, string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name is "." or ".." || name != name.Trim() || name.EndsWith('.') || name.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0 || name.Contains('/') || name.Contains('\\')) throw new ArgumentException("Podaj samą poprawną nazwę, bez ścieżki.");
        ValidatePath(root, parent);
        if (!Directory.Exists(parent)) throw new DirectoryNotFoundException(parent);
        return ValidatePath(root, System.IO.Path.Combine(parent, name));
    }
    public static FolderListing List(string root, string directory)
    {
        ValidatePath(root, directory);
        var entries = new List<FolderEntry>(); var errors = new List<string>();
        try
        {
            foreach (var path in Directory.EnumerateFileSystemEntries(directory))
            {
                try
                {
                    var attributes = File.GetAttributes(path);
                    if (attributes.HasFlag(FileAttributes.ReparsePoint)) continue;
                    entries.Add(new(path, System.IO.Path.GetFileName(path), attributes.HasFlag(FileAttributes.Directory)));
                }
                catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(ex.Message); }
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(ex.Message); }
        return new(entries.OrderByDescending(e => e.IsDirectory).ThenBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToArray(), errors);
    }
    public static FolderListing Search(string root, string query, CancellationToken cancellation = default, int resultLimit = 500)
    {
        var pending = new Stack<string>(); pending.Push(root);
        var results = new List<FolderEntry>(); var errors = new List<string>(); var visited = 0;
        while (pending.TryPop(out var directory))
        {
            cancellation.ThrowIfCancellationRequested();
            if (++visited > 20000) return new(results, errors, true);
            var listing = List(root, directory); errors.AddRange(listing.Errors);
            foreach (var entry in listing.Entries)
            {
                cancellation.ThrowIfCancellationRequested();
                if (entry.IsDirectory) pending.Push(entry.Path);
                else if (entry.Name.Contains(query, StringComparison.OrdinalIgnoreCase))
                {
                    results.Add(entry with { Name = System.IO.Path.GetRelativePath(root, entry.Path) });
                    if (results.Count >= resultLimit) return new(results, errors, true);
                }
            }
        }
        return new(results.OrderBy(e => e.Name, StringComparer.OrdinalIgnoreCase).ToArray(), errors);
    }
    public static string Create(string root, string parent, string name, bool directory)
    {
        var path = ChildPath(root, parent, name);
        if (File.Exists(path) || Directory.Exists(path)) throw new IOException("Plik lub folder o tej nazwie już istnieje.");
        if (directory) Directory.CreateDirectory(path);
        else using (new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None)) { }
        return path;
    }
    public static string RenameFile(string root, string path, string name)
    {
        path = ValidatePath(root, path);
        if (!File.Exists(path)) throw new FileNotFoundException("Nie znaleziono pliku.", path);
        var destination = ChildPath(root, System.IO.Path.GetDirectoryName(path)!, name);
        if (SamePath(path, destination)) return path;
        File.Move(path, destination, false); return destination;
    }
}

public sealed class NavigationHistory<T> where T : class
{
    private readonly List<T> items = []; private int index = -1;
    public IReadOnlyList<T> Items => items;
    public int Index => index;
    public void Restore(IEnumerable<T> values, int current) { items.Clear(); items.AddRange(values.Take(200)); index = items.Count == 0 ? -1 : Math.Clamp(current, 0, items.Count - 1); }
    public bool CanBack => index > 0;
    public bool CanForward => index >= 0 && index < items.Count - 1;
    public void Visit(T item)
    {
        if (index >= 0 && ReferenceEquals(items[index], item)) return;
        if (index + 1 < items.Count) items.RemoveRange(index + 1, items.Count - index - 1);
        items.Add(item); index = items.Count - 1;
        if (items.Count > 200) { items.RemoveAt(0); index--; }
    }
    public T? Move(int direction)
    {
        if (direction is not (-1 or 1) || index + direction < 0 || index + direction >= items.Count) return null;
        index += direction; return items[index];
    }
    public void Remove(T item)
    {
        var current = index >= 0 ? items[index] : null;
        items.RemoveAll(value => ReferenceEquals(value, item));
        index = current is null ? -1 : items.FindIndex(value => ReferenceEquals(value, current));
        if (index < 0 && items.Count > 0) index = items.Count - 1;
    }
}
