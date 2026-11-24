using System.Text.RegularExpressions;
using Avalonia.Media;
using AvaloniaEdit.Document;
using AvaloniaEdit.Rendering;
namespace Noteix.Editor;

// XML handles multiline attributes; this overlay distinguishes XAML markup heads and named arguments.
public sealed class XamlMarkupColorizer(Func<string?> path, Func<bool> dark) : DocumentColorizingTransformer
{
    private static readonly Regex Markup = new(@"\{(?!\})(?<head>[\w:]+)|(?<argument>\b(?:Path|Mode|Source|RelativeSource|ElementName|Converter|StringFormat|FallbackValue|TargetNullValue|UpdateSourceTrigger))\s*=", RegexOptions.Compiled, TimeSpan.FromMilliseconds(50));
    public static IEnumerable<(int Offset, int Length)> Tokens(string text)
    {
        foreach (Match match in Markup.Matches(text))
        {
            var token = match.Groups["head"].Success ? match.Groups["head"] : match.Groups["argument"];
            yield return (token.Index, token.Length);
        }
    }
    protected override void ColorizeLine(DocumentLine line)
    {
        if (System.IO.Path.GetExtension(path() ?? "").ToLowerInvariant() is not (".xaml" or ".axaml")) return;
        var text = CurrentContext.Document.GetText(line);
        if (text.Contains("<!--", StringComparison.Ordinal)) return;
        var brush = new SolidColorBrush(Color.Parse(dark() ? "#C586C0" : "#795E9F"));
        try
        {
            foreach (var (offset, length) in Tokens(text)) ChangeLinePart(line.Offset + offset, line.Offset + offset + length, element => element.TextRunProperties.SetForegroundBrush(brush));
        }
        catch (RegexMatchTimeoutException) { /* Keep XML coloring on unusually long lines. */ }
    }
}
