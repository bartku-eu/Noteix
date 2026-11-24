using TextMateSharp.Grammars;
using TextMateSharp.Registry;
using Noteix.Editor;
namespace Noteix.Editor.Tests;
public class GrammarRegressionTests
{
    private static List<(string Text, string Scopes)> Tokens(string extension, params string[] lines)
    {
        var registry = new Registry(new NoteixGrammarOptions(ThemeName.DarkPlus));
        var grammar = registry.LoadGrammar(SyntaxCatalog.Scope("file." + extension));
        var state = grammar.TokenizeLine("").RuleStack; var result = new List<(string, string)>();
        foreach (var line in lines)
        {
            var parsed = grammar.TokenizeLine(line, state, TimeSpan.FromSeconds(1)); state = parsed.RuleStack;
            result.AddRange(parsed.Tokens.Select(t => (line.Substring(t.StartIndex, Math.Min(line.Length, t.EndIndex) - t.StartIndex), string.Join(" ", t.Scopes))));
        }
        return result;
    }
    [Fact] public void CSharpDistinguishesTypesAndInterpolation()
    {
        var tokens = Tokens("cs", "public class Sample { string value = $\"Hello {name}\"; }");
        Assert.Contains(tokens, t => t.Text == "Sample" && t.Scopes.Contains("entity.name.type.class"));
        Assert.Contains(tokens, t => t.Text == "string" && t.Scopes.Contains("keyword.type"));
        Assert.Contains(tokens, t => t.Text == "name" && t.Scopes.Contains("interpolation"));
    }
    [Fact] public void CSharpMultilineCommentAndRawStringRetainState()
    {
        var tokens = Tokens("cs", "/* comment", "continued */", "var text = \"\"\"", "raw content", "\"\"\";", "public class After {}");
        Assert.Contains(tokens, t => t.Text.Contains("continued") && t.Scopes.Contains("comment.block"));
        Assert.Contains(tokens, t => t.Text.Contains("raw content") && t.Scopes.Contains("string"));
        Assert.Contains(tokens, t => t.Text == "After" && t.Scopes.Contains("entity.name.type"));
    }
    [Fact] public void RazorMixesHtmlAndCSharp()
    {
        var tokens = Tokens("razor", "@page \"/counter\"", "<h1 class=\"title\">Hello</h1>", "@code {", "    private int count = 0;", "}");
        Assert.Contains(tokens, t => t.Text == "h1" && t.Scopes.Contains("entity.name.tag"));
        Assert.Contains(tokens, t => t.Text == "private" && t.Scopes.Contains("storage.modifier"));
        Assert.Contains(tokens, t => t.Text == "int" && t.Scopes.Contains("keyword.type"));
    }
    [Fact] public void TsxAndJsoncHaveTheirOwnScopes()
    {
        Assert.Contains(Tokens("tsx", "const App = () => <div title=\"hello\">{name}</div>;"), t => t.Scopes.Contains("entity.name.tag"));
        Assert.Contains(Tokens("jsonc", "// allowed comment", "{ \"name\": true }"), t => t.Scopes.Contains("comment.line"));
    }
    [Fact] public void XamlOverlayRecognizesBindingResourceAndArguments()
    {
        var line = "<TextBlock Text=\"{Binding Path=Name, Mode=TwoWay}\" Foreground=\"{DynamicResource Ink}\" />";
        var words = XamlMarkupColorizer.Tokens(line).Select(t => line.Substring(t.Offset, t.Length)).ToArray();
        Assert.Equal(new[] { "Binding", "Path", "Mode", "DynamicResource" }, words);
    }
}
