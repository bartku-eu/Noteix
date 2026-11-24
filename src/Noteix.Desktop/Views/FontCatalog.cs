using Avalonia.Media;
namespace Noteix.Desktop.Views;

public static class FontCatalog
{
    public static string[] Families(string configured)
    {
        var current = Primary(configured);
        var names = FontManager.Current.SystemFonts.Select(font => font.Name).Where(name => !string.IsNullOrWhiteSpace(name))
            .Append(current).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(name => name, StringComparer.CurrentCultureIgnoreCase).ToArray();
        return names.Length == 0 ? ["Consolas"] : names;
    }
    public static string Primary(string configured) => configured.Split(',')[0].Trim() is { Length: > 0 } name ? name : "Consolas";
}
