using System.Globalization;
namespace Noteix.Desktop.Views;

public sealed record AboutStrings(
    string DialogTitle,
    string VersionLabel,
    string BuildLabel,
    string Description,
    string CreatorLabel,
    string WebsiteLabel,
    string GitHubLabel,
    string FacebookLabel,
    string XLabel,
    string SoonLabel,
    string Copyright,
    string OpenLinkPrefix);

/// <summary>Polish and English copy for the shared About panel; Polish is the default.</summary>
public static class AboutLocalization
{
    public const string WebsiteUrl = "https://bartku.eu";
    public const string GitHubUrl = "https://github.bartku.eu";
    public static AboutStrings For(CultureInfo culture)
    {
        var english = string.Equals(culture.TwoLetterISOLanguageName, "en", StringComparison.OrdinalIgnoreCase);
        var year = DateTime.Now.Year;
        return english
            ? new AboutStrings(
                "About", "Version", "Build",
                "A simple, modern text editor with tabs, two panes and project folder support.",
                "Creator", "Website", "GitHub", "Facebook", "X", "Coming soon",
                $"© {year} BARTKU.EU", "Open")
            : new AboutStrings(
                "O aplikacji", "Wersja", "Build",
                "Prosty, nowoczesny edytor tekstu z kartami, dwoma panelami i obsługą folderów projektów.",
                "Twórca", "Strona internetowa", "GitHub", "Facebook", "X", "wkrótce",
                $"© {year} BARTKU.EU", "Otwórz");
    }
}
