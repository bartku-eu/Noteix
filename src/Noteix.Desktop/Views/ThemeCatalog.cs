using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Styling;
using Noteix.Core;
using TextMateSharp.Grammars;
namespace Noteix.Desktop.Views;

public static class ThemeCatalog
{
    public static string[] Names { get; } = ["Klasyczna", "Grafit", "Głębia oceanu", "Śliwkowy zmierzch", "Piaskowa"];
    public static ThemeName Syntax(AppPalette palette, bool dark) => (palette, dark) switch
    {
        (AppPalette.Graphite, true) => ThemeName.DarkPlus,
        (AppPalette.Ocean, true) => ThemeName.TomorrowNightBlue,
        (AppPalette.Plum, true) => ThemeName.DimmedMonokai,
        (AppPalette.Sand, true) => ThemeName.SolarizedDark,
        (AppPalette.Sand, false) => ThemeName.SolarizedLight,
        (AppPalette.Plum, false) => ThemeName.QuietLight,
        _ => dark ? ThemeName.DarkPlus : ThemeName.LightPlus
    };
    public static void Apply(Window window, AppPalette palette)
    {
        foreach (var dark in new[] { false, true })
        {
            string[] colors = (palette, dark) switch
            {
                (AppPalette.Graphite, true) => ["#E1E4EA", "#A1A7B3", "#ABB1BC", "#202228", "#292C33", "#30343C", "#414650", "#3B414E", "#9DBBFF", "#252830"],
                (AppPalette.Graphite, false) => ["#292F3B", "#737C8A", "#737C8A", "#E6E8ED", "#F7F8FA", "#FFFFFF", "#D9DEE7", "#E1E6F0", "#4969A8", "#F0F2F6"],
                (AppPalette.Ocean, true) => ["#DCEEF6", "#94B7C8", "#A1C7D7", "#082B3C", "#10394B", "#164455", "#285669", "#235369", "#5AD3D7", "#0C3041"],
                (AppPalette.Ocean, false) => ["#153E50", "#608392", "#638897", "#D7EEF4", "#F0FAFC", "#FFFFFF", "#CEE3EA", "#D4EDF1", "#147F95", "#F1F9FB"],
                (AppPalette.Plum, true) => ["#F0E5F5", "#BBA6C9", "#C8B1D4", "#2D2238", "#382B46", "#44324F", "#5C456B", "#503B60", "#D6A4F2", "#30243C"],
                (AppPalette.Plum, false) => ["#46324F", "#8D7199", "#90789B", "#EDDFEF", "#FBF5FC", "#FFFFFF", "#E6D6EA", "#EEDFF2", "#945BAE", "#F8F1FA"],
                (AppPalette.Sand, true) => ["#E5D9BA", "#B5AA8D", "#BDB399", "#30312A", "#3A3C32", "#444638", "#5B5D4A", "#525441", "#D5BE74", "#34362C"],
                (AppPalette.Sand, false) => ["#514A37", "#938970", "#91866C", "#EEE4CB", "#FCF8EB", "#FFFCF5", "#E4DAC2", "#EDE3CC", "#92722F", "#F8F3E4"],
                (_, true) => ["#E5ECFF", "#99ACCB", "#ABB2BE", "#18253B", "#202F46", "#223149", "#34465F", "#2C4160", "#74AAFF", "#1E2C42"],
                _ => ["#101D4D", "#7386A8", "#737B87", "#E6F0FE", "#F9FBFF", "#FFFFFF", "#E0E9F6", "#D6E7FD", "#1765FF", "#F6FAFF"]
            };
            var variant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
            if (!window.Resources.ThemeDictionaries.TryGetValue(variant, out var existing))
                window.Resources.ThemeDictionaries[variant] = existing = new Avalonia.Controls.ResourceDictionary();
            var resources = (Avalonia.Controls.ResourceDictionary)existing;
            var keys = new[] { "Ink", "MutedInk", "IconInk", "TitleSurface", "TabSurface", "CardSurface", "Hairline", "SoftHover", "AccentInk", "HomeSurface" };
            for (var i = 0; i < keys.Length; i++) resources[keys[i]] = new SolidColorBrush(Color.Parse(colors[i]));
            resources["ComboBoxDropDownBackground"] = resources["CardSurface"];
            resources["ComboBoxDropDownBorderBrush"] = resources["Hairline"];
            resources["ComboBoxDropDownGlyphForeground"] = resources["IconInk"];
            resources["TextControlPlaceholderForeground"] = resources["MutedInk"];
            var panelColor = Color.Parse(colors[4]);
            resources["SearchSurface"] = new SolidColorBrush(Color.FromArgb(232, panelColor.R, panelColor.G, panelColor.B));
        }
    }
}
