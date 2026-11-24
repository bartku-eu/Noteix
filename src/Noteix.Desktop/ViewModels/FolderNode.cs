using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Desktop.ViewModels;

public partial class FolderNode : ObservableObject
{
    private static readonly Geometry FolderGeometry = Geometry.Parse("M2,5 L2,3 8,3 10,5 18,5 18,16 2,16 Z");
    private static readonly Geometry HtmlGeometry = Geometry.Parse("M5,3 L2,10 5,17 M15,3 L18,10 15,17");
    private static readonly Geometry CssGeometry = Geometry.Parse("M7,4 L4,16 M13,4 L10,16 M4,8 L16,8 M3,12 L14,12");
    private static readonly Geometry ScriptGeometry = Geometry.Parse("M12,4 L12,13 A3,3 0 0 1 6,13");
    private static readonly Geometry MarkdownGeometry = Geometry.Parse("M3,14 L3,6 7,11 11,6 11,14");
    private static readonly Geometry CSharpGeometry = Geometry.Parse("M14,5 A5,5 0 1 0 14,15");
    private static readonly Geometry ConfigGeometry = Geometry.Parse("M4,5 L9,5 M12,5 L16,5 M4,10 L9,10 M12,10 L16,10 M4,15 L9,15 M12,15 L16,15");
    private static readonly Geometry FileGeometry = Geometry.Parse("M4,2 L11,2 16,7 16,18 4,18 Z M11,2 L11,7 16,7");
    // Coloured file-type glyphs stay recognisable in the light and dark variants of every palette.
    private static readonly IBrush FolderBrush = new SolidColorBrush(Color.Parse("#4C8DF6"));
    private static readonly IBrush HtmlBrush = new SolidColorBrush(Color.Parse("#E2703A"));
    private static readonly IBrush CssBrush = new SolidColorBrush(Color.Parse("#4C8DF6"));
    private static readonly IBrush ScriptBrush = new SolidColorBrush(Color.Parse("#D8A72E"));
    private static readonly IBrush MarkdownBrush = new SolidColorBrush(Color.Parse("#7C8DA6"));
    private static readonly IBrush CSharpBrush = new SolidColorBrush(Color.Parse("#A46BE0"));
    private static readonly IBrush ConfigBrush = new SolidColorBrush(Color.Parse("#3FB08A"));
    private static readonly IBrush FileBrush = new SolidColorBrush(Color.Parse("#8A9BB5"));
    private readonly string root;
    private readonly DocumentRegistry registry;
    private bool loaded;
    public string Path { get; }
    public string Name { get; }
    public bool IsDirectory { get; }
    public bool IsPlaceholder { get; }
    public Geometry IconGeometry { get; }
    public IBrush IconBrush { get; }
    public string Label => Name + (registry.Find(Path)?.IsModified == true ? " •" : "");
    public ObservableCollection<FolderNode> Children { get; } = [];
    [ObservableProperty] private bool isExpanded;
    [ObservableProperty] private string? error;
    public FolderNode(string root, FolderEntry entry, DocumentRegistry registry, bool placeholder = false)
    {
        this.root = root; this.registry = registry; Path = entry.Path; Name = entry.Name; IsDirectory = entry.IsDirectory; IsPlaceholder = placeholder;
        (IconGeometry, IconBrush) = entry.IsDirectory
            ? (FolderGeometry, FolderBrush)
            : System.IO.Path.GetExtension(entry.Path).ToLowerInvariant() switch
            {
                ".html" or ".htm" or ".xml" or ".razor" or ".cshtml" => (HtmlGeometry, HtmlBrush),
                ".css" or ".scss" => (CssGeometry, CssBrush),
                ".js" or ".jsx" or ".ts" or ".tsx" => (ScriptGeometry, ScriptBrush),
                ".json" or ".jsonc" or ".yaml" or ".yml" or ".ini" or ".config" or ".csproj" or ".slnx" or ".props" or ".targets" => (ConfigGeometry, ConfigBrush),
                ".md" => (MarkdownGeometry, MarkdownBrush),
                ".cs" or ".csx" or ".xaml" or ".axaml" => (CSharpGeometry, CSharpBrush),
                _ => (FileGeometry, FileBrush)
            };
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
