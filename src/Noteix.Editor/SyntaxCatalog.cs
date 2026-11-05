using System.Xml;
using AvaloniaEdit.Highlighting;
using AvaloniaEdit.Highlighting.Xshd;

namespace Noteix.Editor;

public static class SyntaxCatalog
{
    private static readonly System.Collections.Concurrent.ConcurrentDictionary<(string, bool), IHighlightingDefinition> Cache = new();
    private static readonly Dictionary<string, string> Names = new(StringComparer.OrdinalIgnoreCase)
    {
        [".html"] = "HTML",
        [".htm"] = "HTML",
        [".xml"] = "XML",
        [".css"] = "CSS",
        [".js"] = "JavaScript",
        [".json"] = "JSON",
        [".cs"] = "C#",
        [".yaml"] = "YAML",
        [".yml"] = "YAML",
        [".md"] = "Markdown",
        [".markdown"] = "Markdown",
        [".ini"] = "INI",
        [".sql"] = "SQL"
    };
    public static bool IsCode(string? path) => path is not null && Names.ContainsKey(Path.GetExtension(path));
    public static IHighlightingDefinition? Get(string? path, bool dark)
    {
        var extension = Path.GetExtension(path ?? "").ToLowerInvariant();
        if (!Names.TryGetValue(extension, out var name)) return null;
        if (Cache.TryGetValue((extension, dark), out var cached)) return cached;
        var comment = dark ? "#83BA92" : "#528366";
        var literal = dark ? "#E4BA93" : "#A23C4F";
        var keyword = dark ? "#8FBAFF" : "#245FD2";
        var number = dark ? "#B6A0EE" : "#7D49A8";
        var rules = "";
        if (extension is ".html" or ".htm" or ".xml") rules = """
            <Span color="Comment" begin="&lt;!--" end="--&gt;" />
            <Span color="Keyword" begin="&lt;" end="&gt;"><RuleSet><Span color="String" begin="&quot;" end="&quot;"/><Span color="String" begin="'" end="'"/></RuleSet></Span>
            """;
        else if (extension is ".md" or ".markdown") rules = """
            <Rule color="Keyword">^\s*\#{1,6}\s.*$</Rule>
            <Span color="String" begin="`" end="`" />
            <Rule color="Number">\*\*[^*]+\*\*</Rule>
            <Rule color="Keyword">\[[^\]]+\]\([^)]+\)</Rule>
            """;
        else
        {
            if (extension is ".yaml" or ".yml" or ".ini") rules += "<Span color=\"Comment\" begin=\"#\" />";
            if (extension == ".ini") rules += "<Span color=\"Comment\" begin=\";\" /><Rule color=\"Keyword\">^\\s*\\[[^\\]]+\\]</Rule>";
            if (extension == ".sql") rules += "<Span color=\"Comment\" begin=\"--\" />";
            if (extension is ".js" or ".cs") rules += "<Span color=\"Comment\" begin=\"//\" />";
            if (extension is ".js" or ".cs" or ".css" or ".sql") rules += "<Span color=\"Comment\" begin=\"/\\*\" end=\"\\*/\" />";
            rules += """
                <Span color="String" begin="&quot;" end="&quot;" escapeCharacter="\" />
                <Span color="String" begin="'" end="'" escapeCharacter="\" />
                <Rule color="Number">\b\d+(\.\d+)?\b</Rule>
                <Keywords color="Keyword"><Word>true</Word><Word>false</Word><Word>null</Word><Word>public</Word><Word>private</Word><Word>class</Word><Word>namespace</Word><Word>using</Word><Word>return</Word><Word>new</Word><Word>void</Word><Word>var</Word><Word>string</Word><Word>int</Word><Word>bool</Word><Word>if</Word><Word>else</Word><Word>for</Word><Word>foreach</Word><Word>while</Word><Word>async</Word><Word>await</Word><Word>function</Word><Word>const</Word><Word>let</Word><Word>import</Word><Word>export</Word><Word>SELECT</Word><Word>FROM</Word><Word>WHERE</Word><Word>JOIN</Word><Word>INSERT</Word><Word>UPDATE</Word><Word>DELETE</Word><Word>CREATE</Word><Word>TABLE</Word><Word>ORDER</Word><Word>BY</Word></Keywords>
                """;
            if (extension is ".css" or ".yaml" or ".yml" or ".ini") rules += "<Rule color=\"Keyword\">[\\w-]+(?=\\s*[:=])</Rule>";
        }
        var xml = $"""
            <SyntaxDefinition name="{name}" xmlns="http://icsharpcode.net/sharpdevelop/syntaxdefinition/2008">
             <Color name="Comment" foreground="{comment}"/><Color name="String" foreground="{literal}"/><Color name="Keyword" foreground="{keyword}"/><Color name="Number" foreground="{number}"/>
             <RuleSet ignoreCase="{(extension == ".sql" ? "true" : "false")}">{rules}</RuleSet>
            </SyntaxDefinition>
            """;
        using var reader = XmlReader.Create(new StringReader(xml));
        var definition = HighlightingLoader.Load(reader, HighlightingManager.Instance);
        Cache[(extension, dark)] = definition;
        return definition;
    }
}
