using TextMateSharp.Grammars;
using TextMateSharp.Internal.Grammars.Parser;
using TextMateSharp.Internal.Types;
namespace Noteix.Editor;

public sealed class NoteixGrammarOptions(ThemeName theme) : RegistryOptions(theme), TextMateSharp.Registry.IRegistryOptions
{
    public new IRawGrammar GetGrammar(string scopeName)
    {
        var grammar = base.GetGrammar(scopeName);
        if (scopeName != "text.html.cshtml" || grammar is null) return grammar!;
        grammar = grammar.Clone();
        // The bundled Razor grammar predates Blazor @code and has escaped brace rules.
        // Keep upstream HTML/directives, but enter C# with normal nested C# scopes.
        if (grammar.GetRepository().GetProp("razor-code-block") is Raw block)
        {
            block["begin"] = @"(?:@(?:(?:code|functions)\b\s*)?)?\{";
            block["end"] = @"\}";
            block["contentName"] = "source.cs";
            block.SetPatterns(new List<IRawRule> { new Raw { ["include"] = "source.cs" } });
        }
        return grammar;
    }
}
