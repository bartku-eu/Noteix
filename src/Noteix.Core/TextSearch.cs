using System.Text.RegularExpressions;
namespace Noteix.Core;

public sealed record SearchOptions(bool MatchCase = false, bool WholeWord = false, bool Regex = false);
public readonly record struct TextMatch(int Offset, int Length);
public static class TextSearch
{
    private static Regex Pattern(string query, SearchOptions options)
    {
        if (query.Length == 0) throw new ArgumentException("Wpisz szukany tekst.");
        var pattern = options.Regex ? query : Regex.Escape(query);
        if (options.WholeWord) pattern = @"(?<!\w)(?:" + pattern + @")(?!\w)";
        return new Regex(pattern, RegexOptions.CultureInvariant | (options.MatchCase ? RegexOptions.None : RegexOptions.IgnoreCase), TimeSpan.FromMilliseconds(500));
    }
    public static IReadOnlyList<TextMatch> All(string text, string query, SearchOptions options)
    {
        var results = new List<TextMatch>();
        var pattern = Pattern(query, options);
        foreach (Match match in pattern.Matches(text))
        {
            results.Add(new(match.Index, match.Length));
            if (results.Count >= 10000) break;
        }
        return results;
    }
    public static TextMatch? Next(string text, string query, int start, SearchOptions options)
    {
        var regex = Pattern(query, options);
        var match = regex.Match(text, Math.Clamp(start, 0, text.Length));
        if (!match.Success) match = regex.Match(text);
        return match.Success ? new(match.Index, match.Length) : null;
    }
    public static (string Text, int Count) ReplaceAll(string text, string query, string replacement, SearchOptions options)
    {
        var count = 0;
        var result = Pattern(query, options).Replace(text, match => { count++; return options.Regex ? match.Result(replacement) : replacement; });
        return (result, count);
    }
    public static string ReplaceAt(string text, string query, string replacement, TextMatch selection, SearchOptions options)
    {
        var match = Pattern(query, options).Match(text, selection.Offset);
        if (!match.Success || match.Index != selection.Offset || match.Length != selection.Length) throw new ArgumentException("Zaznaczenie nie odpowiada wyszukiwaniu.");
        return options.Regex ? match.Result(replacement) : replacement;
    }
}
