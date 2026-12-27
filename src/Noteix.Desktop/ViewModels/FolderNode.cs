using System.Collections.ObjectModel;
using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using Noteix.Core;
using Noteix.Editor;
namespace Noteix.Desktop.ViewModels;

public partial class FolderNode : ObservableObject
{
    private static readonly Geometry FolderGeometry = Geometry.Parse("M 3,6 Q 3,4.5 4.5,4.5 L 8.2,4.5 Q 9.2,4.5 9.8,5.2 L 10.8,6.5 L 15.5,6.5 Q 17,6.5 17,8 L 17,15.5 Q 17,17 15.5,17 L 4.5,17 Q 3,17 3,15.5 Z");
    private static readonly Geometry HtmlGeometry = Geometry.Parse("M 6.5,4 Q 5.5,3 4.5,4 L 2,9.8 Q 1.5,10.5 2,11.2 L 4.5,17 Q 5.5,18 6.5,17 M 13.5,4 Q 14.5,3 15.5,4 L 18,9.8 Q 18.5,10.5 18,11.2 L 15.5,17 Q 14.5,18 13.5,17");
    private static readonly Geometry CssGeometry = Geometry.Parse("M 8.2,4 Q 9,2.8 10,4 L 7.4,16 Q 7,17.2 6,16 M 14.2,4 Q 15,2.8 16,4 L 13.4,16 Q 13,17.2 12,16 M 4.5,8.5 Q 9.5,8 14.5,8.5 M 4,12.5 Q 9,12 14,12.5");
    private static readonly Geometry ScriptGeometry = Geometry.Parse("M 12.5,4.5 Q 12.5,3.5 12.5,4.5 L 12.5,12.5 Q 12.5,16.5 9.2,16.5 Q 6,16.5 6,13");
    private static readonly Geometry MarkdownGeometry = Geometry.Parse("M 3.5,15 Q 3.5,14 3.5,13 L 3.5,6.5 Q 3.5,5 4.5,6 L 7,10 L 9.5,6 Q 10.5,5 10.5,6.5 L 10.5,13 Q 10.5,14 10.5,15");
    private static readonly Geometry CSharpGeometry = Geometry.Parse("M 14.5,6 Q 13.2,4.5 11,4.5 Q 6,4.5 5,10 Q 4.5,15.5 11,15.5 Q 13.5,15.5 14.5,14");
    private static readonly Geometry ConfigGeometry = Geometry.Parse("M 3.5,5.5 Q 3.5,4.5 4.5,4.5 L 7.5,4.5 M 10,4.5 L 15,4.5 M 3.5,10 Q 3.5,9 4.5,9 L 7,9 M 9.5,9 L 15,9 M 3.5,14.5 Q 3.5,13.5 4.5,13.5 L 9,13.5 M 11.5,13.5 L 15,13.5");
    private static readonly Geometry FileGeometry = Geometry.Parse("M 5,3 Q 5,2 6,2 L 11.5,2 Q 12.3,2 12.8,2.5 L 15.5,5.2 Q 16,5.7 16,6.5 L 16,16 Q 16,17 15,17 L 6,17 Q 5,17 5,16 Z M 11.5,2.2 L 11.5,5.5 Q 11.5,6.5 12.5,6.5 L 15.5,6.5");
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
