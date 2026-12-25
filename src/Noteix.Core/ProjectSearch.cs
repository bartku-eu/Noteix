using System.IO.Enumeration;
using System.Text;
using System.Text.RegularExpressions;

namespace Noteix.Core;

public sealed record ProjectSearchRequest(string Root, string Query, SearchOptions Options, string? IncludeMask = null, string? ExcludeMask = null, int MaxResults = 2000, long MaxFileBytes = 10 * 1024 * 1024);
public sealed record ProjectSearchMatch(int Line, int Column, int Length, string Preview);
public sealed record ProjectSearchFile(string Path, IReadOnlyList<ProjectSearchMatch> Matches);
public sealed record ProjectSearchResult(IReadOnlyList<ProjectSearchFile> Files, int TotalMatches, bool Truncated, IReadOnlyList<string> Errors);

/// <summary>Searches text files in a project folder without modifying any file.</summary>
public static class ProjectSearch
{
    private static readonly string[] ExcludedDirectories = [".git", "bin", "obj", "node_modules", "Releases", "artifacts", ".vs", "dist"];

    public static ProjectSearchResult Search(ProjectSearchRequest request, CancellationToken token = default, IReadOnlyDictionary<string, string>? openBuffers = null)
    {
        if (string.IsNullOrWhiteSpace(request.Query)) throw new ArgumentException("Wpisz szukany tekst.");
        var root = Path.GetFullPath(request.Root);
        var includes = Masks(request.IncludeMask); var excludes = Masks(request.ExcludeMask);
        var files = new List<ProjectSearchFile>(); var errors = new List<string>();
        var total = 0; var truncated = false; var seen = new HashSet<string>(OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        var overrides = openBuffers is null ? new Dictionary<string, string>() : new Dictionary<string, string>(openBuffers, OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal);
        foreach (var file in EnumerateFiles(root, errors, token))
        {
            token.ThrowIfCancellationRequested();
            if (!MatchesMasks(file, root, includes, excludes)) continue;
            seen.Add(file);
            string? text = overrides.TryGetValue(file, out var open) ? open : TryRead(file, request.MaxFileBytes);
            if (text is null) continue;
            if (SearchText(file, text, request, files, ref total, ref truncated, errors)) break;
            if (truncated) break;
        }
        // Open modified buffers for files that no longer exist on disk should still be searchable.
        foreach (var pair in overrides)
        {
            token.ThrowIfCancellationRequested();
            var full = Path.GetFullPath(pair.Key);
            if (seen.Contains(full) || !full.StartsWith(root.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar, OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal)) continue;
            if (!MatchesMasks(full, root, includes, excludes)) continue;
            if (SearchText(full, pair.Value, request, files, ref total, ref truncated, errors)) break;
            if (truncated) break;
        }
        return new(files.OrderBy(f => f.Path, StringComparer.OrdinalIgnoreCase).ToArray(), total, truncated, errors);
    }

    private static bool SearchText(string path, string text, ProjectSearchRequest request, List<ProjectSearchFile> files, ref int total, ref bool truncated, List<string> errors)
    {
        try
        {
            var matches = TextSearch.All(text, request.Query, request.Options);
            if (matches.Count == 0) return false;
            var starts = LineStarts(text);
            var found = new List<ProjectSearchMatch>();
            foreach (var match in matches)
            {
                if (total >= request.MaxResults) { truncated = true; break; }
                var lineIndex = FindLine(starts, match.Offset);
                var lineStart = starts[lineIndex]; var lineEnd = lineIndex + 1 < starts.Count ? starts[lineIndex + 1] : text.Length;
                while (lineEnd > lineStart && (text[lineEnd - 1] == '\r' || text[lineEnd - 1] == '\n')) lineEnd--;
                var lineText = text[lineStart..lineEnd].Trim();
                if (lineText.Length > 220) lineText = lineText[..220] + "…";
                found.Add(new ProjectSearchMatch(lineIndex + 1, match.Offset - lineStart + 1, match.Length, lineText));
                total++;
            }
            if (found.Count > 0) files.Add(new ProjectSearchFile(path, found));
            return truncated;
        }
        catch (RegexMatchTimeoutException) { errors.Add(Path.GetFileName(path) + ": wyszukiwanie trwało zbyt długo."); return false; }
        catch (ArgumentException ex) { errors.Add(ex.Message); return true; }
    }

    private static IEnumerable<string> EnumerateFiles(string root, List<string> errors, CancellationToken token)
    {
        var pending = new Stack<string>(); pending.Push(root);
        while (pending.Count > 0)
        {
            token.ThrowIfCancellationRequested();
            var directory = pending.Pop();
            string[] entries;
            try { entries = Directory.GetFileSystemEntries(directory); }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { errors.Add(directory + ": " + ex.Message); continue; }
            foreach (var entry in entries.OrderBy(e => e, StringComparer.OrdinalIgnoreCase))
            {
                token.ThrowIfCancellationRequested();
                if (Directory.Exists(entry))
                {
                    var name = Path.GetFileName(entry);
                    if (ExcludedDirectories.Contains(name, StringComparer.OrdinalIgnoreCase) || name.StartsWith('.')) continue;
                    pending.Push(entry);
                }
                else
                {
                    try { if ((File.GetAttributes(entry) & FileAttributes.Hidden) != 0) continue; } catch (IOException) { }
                    yield return Path.GetFullPath(entry);
                }
            }
        }
    }

    private static string? TryRead(string path, long maxBytes)
    {
        try
        {
            var info = new FileInfo(path);
            if (!info.Exists || info.Length > maxBytes || info.Length == 0) return null;
            var bytes = File.ReadAllBytes(path);
            var probe = Math.Min(bytes.Length, 8192);
            for (var i = 0; i < probe; i++) if (bytes[i] == 0) return null;
            return TextCodec.Decode(bytes).Text;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidDataException or DecoderFallbackException) { return null; }
    }

    private static string[] Masks(string? value) => string.IsNullOrWhiteSpace(value) ? [] : value.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    private static bool MatchesMasks(string path, string root, string[] includes, string[] excludes)
    {
        var relative = Path.GetRelativePath(root, path).Replace('\\', '/');
        var name = Path.GetFileName(path);
        bool Any(string[] masks) => masks.Any(m => FileSystemName.MatchesSimpleExpression(m, relative, ignoreCase: true) || FileSystemName.MatchesSimpleExpression(m, name, ignoreCase: true));
        if (includes.Length > 0 && !Any(includes)) return false;
        return excludes.Length == 0 || !Any(excludes);
    }
    private static List<int> LineStarts(string text)
    {
        var starts = new List<int> { 0 };
        for (var i = 0; i < text.Length; i++) if (text[i] == '\n') starts.Add(i + 1);
        return starts;
    }
    private static int FindLine(List<int> starts, int offset)
    {
        var index = starts.BinarySearch(offset); if (index >= 0) return index;
        index = ~index - 1; return Math.Clamp(index, 0, starts.Count - 1);
    }
}
