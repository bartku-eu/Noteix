namespace Noteix.Core;
public enum WorkspaceKind { Home, File, Folder }
public enum SplitOrientation { Vertical, Horizontal }
public sealed record Workspace(WorkspaceKind Kind, string Title, string? Path = null)
{
 public static Workspace FromPath(string path)
 {
  var full = System.IO.Path.GetFullPath(path);
  if (Directory.Exists(full)) return new(WorkspaceKind.Folder, new DirectoryInfo(full).Name, full);
  if (File.Exists(full)) return new(WorkspaceKind.File, System.IO.Path.GetFileName(full), full);
  throw new FileNotFoundException("Nie znaleziono ścieżki", full);
 }
}
