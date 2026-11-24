using Noteix.Core;
namespace Noteix.Core.Tests;

public sealed class TextSearchTests
{
    [Fact] public void SearchWraps() => Assert.Equal(new TextMatch(0, 3), TextSearch.Next("one two", "one", 6, new()));
    [Fact] public void LiteralReplacementPreservesDollarSigns() => Assert.Equal("$1 $1", TextSearch.ReplaceAll("a a", "a", "$1", new()).Text);
    [Fact] public void RegexGroupsWork() => Assert.Equal("12-ab", TextSearch.ReplaceAll("ab12", "([a-z]+)([0-9]+)", "$2-$1", new(Regex: true)).Text);
    [Fact] public void WholeWordHonoursUnicode() => Assert.Equal(1, TextSearch.ReplaceAll("żółć żółćx", "żółć", "OK", new(WholeWord: true)).Count);
    [Fact] public void CaseSensitiveSearch() => Assert.Null(TextSearch.Next("ABC", "abc", 0, new(MatchCase: true)));
    [Fact] public void MalformedRegexIsReported() => Assert.ThrowsAny<ArgumentException>(() => TextSearch.Next("text", "[", 0, new(Regex: true)));
    [Fact] public void EmptyQueryIsRejected() => Assert.Throws<ArgumentException>(() => TextSearch.Next("text", "", 0, new()));
    [Fact] public void SingleRegexReplacementPreservesLookbehind() => Assert.Equal("X", TextSearch.ReplaceAt("ab", "(?<=a)b", "X", new(1, 1), new(Regex: true)));
}
