using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Desktop.ViewModels;

public partial class FolderNode : ObservableObject
{
    private readonly string root;
    private readonly DocumentRegistry registry;
    private bool loaded;
    public string Path { get; }
    public string Name { get; }
    public bool IsDirectory { get; }
    public bool IsPlaceholder { get; }
    public string Icon => IsDirectory ? "▱" : System.IO.Path.GetExtension(Path).ToLowerInvariant() switch { ".html" or ".xml" => "◇", ".css" => "#", ".js" or ".json" => "{}", ".md" => "M", ".cs" => "C#", _ => "▤" };
    public string Label => Name + (registry.Find(Path)?.IsModified == true ? " •" : "");
    public ObservableCollection<FolderNode> Children { get; } = [];
    [ObservableProperty] private bool isExpanded;
    [ObservableProperty] private string? error;
    public FolderNode(string root, FolderEntry entry, DocumentRegistry registry, bool placeholder = false)
    {
        this.root = root; this.registry = registry; Path = entry.Path; Name = entry.Name; IsDirectory = entry.IsDirectory; IsPlaceholder = placeholder;
        if (IsDirectory && !placeholder) Children.Add(new(root, new(entry.Path, "Ładowanie…", false), registry, true));
    }
    partial void OnIsExpandedChanged(bool value) { if (value) _ = EnsureChildrenAsync(); }
    public async Task EnsureChildrenAsync()
    {
        if (loaded || !IsDirectory || IsPlaceholder) return;
        loaded = true;
        try
        {
            var listing = await Task.Run(() => FolderFiles.List(root, Path));
            Children.Clear(); foreach (var entry in listing.Entries) Children.Add(new(root, entry, registry));
            Error = listing.Errors.Count == 0 ? null : string.Join("\n", listing.Errors);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { Children.Clear(); Error = ex.Message; loaded = false; }
    }
    public void UpdateIndicators() { OnPropertyChanged(nameof(Label)); foreach (var child in Children) if (!child.IsPlaceholder) child.UpdateIndicators(); }
}
