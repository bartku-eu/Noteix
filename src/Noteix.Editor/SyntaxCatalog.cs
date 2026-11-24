using TextMateSharp.Grammars;
namespace Noteix.Editor;

public static class SyntaxCatalog
{
    private static readonly RegistryOptions Options = new(ThemeName.DarkPlus);
    private static readonly HashSet<string> Supported = new(StringComparer.OrdinalIgnoreCase)
    {
        ".cs", ".csx", ".xaml", ".axaml", ".xml", ".csproj", ".vbproj", ".fsproj", ".slnx", ".props", ".targets", ".config", ".resx",
        ".razor", ".cshtml", ".html", ".htm", ".css", ".scss", ".sass", ".less", ".js", ".mjs", ".cjs", ".jsx", ".ts", ".tsx", ".json", ".jsonc",
        ".yaml", ".yml", ".md", ".markdown", ".ini", ".sql"
    };
    public static string? Scope(string? path)
    {
        var extension = Path.GetExtension(path ?? "").ToLowerInvariant();
        if (!Supported.Contains(extension)) return null;
        extension = extension switch
        {
            ".xaml" or ".axaml" or ".csproj" or ".vbproj" or ".fsproj" or ".slnx" or ".props" or ".targets" or ".config" or ".resx" => ".xml",
            ".mjs" or ".cjs" => ".js", ".csx" => ".cs", _ => extension
        };
        var language = Options.GetLanguageByExtension(extension);
        return language is null ? null : Options.GetScopeByLanguageId(language.Id);
    }
    public static bool IsCode(string? path) => Scope(path) is not null;
    public static string Name(string? path) => Scope(path) switch
    {
        null => "Tekst", "source.cs" => "C#", "text.xml" when Path.GetExtension(path ?? "").ToLowerInvariant() is ".xaml" or ".axaml" => "XAML",
        "text.xml" => "XML", "text.html.cshtml" => "Razor", "source.tsx" => "TSX", "source.js.jsx" => "JSX",
        _ => Path.GetExtension(path)!.TrimStart('.').ToUpperInvariant()
    };
}
