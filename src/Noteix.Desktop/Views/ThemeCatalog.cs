using Avalonia;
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
        (AppPalette.Ocean, true) => ThemeName.DarkPlus,
        // Dark palettes share the high-contrast DarkPlus token palette on their own blue/purple/olive surfaces.
        (AppPalette.Plum, true) => ThemeName.DarkPlus,
        (AppPalette.Sand, true) => ThemeName.DarkPlus,
        (AppPalette.Sand, false) => ThemeName.SolarizedLight,
        (AppPalette.Plum, false) => ThemeName.QuietLight,
        _ => dark ? ThemeName.DarkPlus : ThemeName.LightPlus
    };
    private static Color Blend(Color from, Color to, double amount) => Color.FromArgb(255,
        (byte)(from.R + (to.R - from.R) * amount),
        (byte)(from.G + (to.G - from.G) * amount),
        (byte)(from.B + (to.B - from.B) * amount));
    private static string[] Colors(AppPalette palette, bool dark) => (palette, dark) switch
            {
                (AppPalette.Graphite, true) => ["#E1E4EA", "#A1A7B3", "#ABB1BC", "#202228", "#292C33", "#30343C", "#414650", "#3B414E", "#9DBBFF", "#252830"],
                (AppPalette.Graphite, false) => ["#292F3B", "#737C8A", "#737C8A", "#E6E8ED", "#F7F8FA", "#FFFFFF", "#D9DEE7", "#E1E6F0", "#4969A8", "#F0F2F6"],
                (AppPalette.Ocean, true) => ["#C3D0D7", "#8398A2", "#91A4AC", "#0B2028", "#102730", "#152E37", "#2B424A", "#233B44", "#3F8996", "#0B2028"],
                (AppPalette.Ocean, false) => ["#153E50", "#608392", "#638897", "#D7EEF4", "#F0FAFC", "#FFFFFF", "#CEE3EA", "#D4EDF1", "#147F95", "#F1F9FB"],
                (AppPalette.Plum, true) => ["#F0E5F5", "#BBA6C9", "#C8B1D4", "#2D2238", "#382B46", "#44324F", "#5C456B", "#503B60", "#D6A4F2", "#30243C"],
                (AppPalette.Plum, false) => ["#46324F", "#8D7199", "#90789B", "#EDDFEF", "#FBF5FC", "#FFFFFF", "#E6D6EA", "#EEDFF2", "#945BAE", "#F8F1FA"],
                (AppPalette.Sand, true) => ["#E5D9BA", "#B5AA8D", "#BDB399", "#30312A", "#3A3C32", "#444638", "#5B5D4A", "#525441", "#D5BE74", "#34362C"],
                (AppPalette.Sand, false) => ["#514A37", "#938970", "#91866C", "#EEE4CB", "#FCF8EB", "#FFFCF5", "#E4DAC2", "#EDE3CC", "#92722F", "#F8F3E4"],
                (_, true) => ["#E5ECFF", "#99ACCB", "#ABB2BE", "#18253B", "#202F46", "#223149", "#34465F", "#2C4160", "#74AAFF", "#1E2C42"],
                _ => ["#101D4D", "#7386A8", "#737B87", "#E6F0FE", "#F9FBFF", "#FFFFFF", "#E0E9F6", "#D6E7FD", "#1765FF", "#F6FAFF"]
            };

    public static Color EditorSurface(AppPalette palette, bool dark) => Color.Parse(Colors(palette, dark)[4]);
    public static Color EditorText(AppPalette palette, bool dark) => Color.Parse(Colors(palette, dark)[0]);

    public static void Apply(Window window, AppPalette palette)
    {
        foreach (var dark in new[] { false, true })
        {
            string[] colors = Colors(palette, dark);
            var variant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
            if (!window.Resources.ThemeDictionaries.TryGetValue(variant, out var existing))
                window.Resources.ThemeDictionaries[variant] = existing = new Avalonia.Controls.ResourceDictionary();
            var resources = (Avalonia.Controls.ResourceDictionary)existing;
            var keys = new[] { "Ink", "MutedInk", "IconInk", "TitleSurface", "TabSurface", "CardSurface", "Hairline", "SoftHover", "AccentInk", "HomeSurface" };
            for (var i = 0; i < keys.Length; i++)
            {
                var color = Color.Parse(colors[i]);
                // No acrylic/transparency: every surface is fully opaque.
                resources[keys[i]] = new SolidColorBrush(Color.FromArgb(0xFF, color.R, color.G, color.B));
            }
            // Outline glyphs take a tone between the muted text and the palette accent, so every palette keeps blue-slate icons.
            var card = Color.Parse(colors[5]);
            var accent = Color.Parse(colors[8]);
            resources["IconInk"] = new SolidColorBrush(Blend(Color.Parse(colors[1]), accent, dark ? 0.62 : 0.58));
            resources["TitleSurface"] = resources["TabSurface"];
            var tabSurface = Color.Parse(colors[4]);
            resources["StripSurface"] = new SolidColorBrush(dark ? Blend(tabSurface, Avalonia.Media.Colors.Black, 0.18) : Blend(tabSurface, Color.Parse(colors[8]), 0.06));
            // One coherent blue workspace: title bar, tabs, toolbar, home and editor share TabSurface.
            resources["HomeSurface"] = resources["TabSurface"];
            resources["SelectionSurface"] = new SolidColorBrush(Blend(card, accent, dark ? 0.30 : 0.14));
            resources["AccentSurface"] = new SolidColorBrush(Blend(card, accent, dark ? 0.40 : 0.20));
            resources["AppMenuHover"] = new SolidColorBrush(Blend(accent, Color.Parse(colors[0]), 0.14));
            resources["AppMenuPressed"] = new SolidColorBrush(Blend(accent, Color.Parse(colors[0]), 0.24));
            resources["TreeViewItemBackgroundSelected"] = resources["SelectionSurface"];
            resources["TreeViewItemBackgroundSelectedPointerOver"] = resources["SelectionSurface"];
            resources["TreeViewItemBackgroundSelectedPressed"] = resources["SelectionSurface"];
            resources["TreeViewItemBackgroundPointerOver"] = resources["SoftHover"];
            resources["TreeViewItemBackgroundPressed"] = resources["SoftHover"];
            resources["ComboBoxDropDownBackground"] = resources["CardSurface"];
            resources["ComboBoxDropDownBorderBrush"] = resources["Hairline"];
            resources["ComboBoxDropDownGlyphForeground"] = resources["IconInk"];
            resources["TextControlPlaceholderForeground"] = resources["MutedInk"];
            // Context menus, submenus and their hover states follow the same palette as the window.
            resources["MenuFlyoutPresenterBackground"] = resources["CardSurface"];
            resources["MenuFlyoutPresenterBorderBrush"] = resources["Hairline"];
            resources["MenuFlyoutItemBackground"] = Brushes.Transparent;
            resources["MenuFlyoutItemBackgroundPointerOver"] = resources["SoftHover"];
            resources["MenuFlyoutItemBackgroundPressed"] = resources["SoftHover"];
            resources["MenuFlyoutItemBackgroundDisabled"] = Brushes.Transparent;
            resources["MenuFlyoutItemForeground"] = resources["Ink"];
            resources["MenuFlyoutItemForegroundPointerOver"] = resources["Ink"];
            resources["MenuFlyoutItemForegroundPressed"] = resources["Ink"];
            resources["MenuFlyoutItemForegroundDisabled"] = resources["MutedInk"];
            resources["MenuFlyoutItemKeyboardAcceleratorTextForeground"] = resources["MutedInk"];
            resources["MenuFlyoutSubItemChevron"] = resources["IconInk"];
            resources["MenuFlyoutSubItemChevronPointerOver"] = resources["IconInk"];
            resources["MenuFlyoutSubItemChevronPressed"] = resources["IconInk"];
            resources["MenuFlyoutSubItemChevronSubMenuOpened"] = resources["IconInk"];
            // Tool tips follow the active palette in both the main window and dialogs.
            resources["ToolTipBackground"] = resources["CardSurface"];
            resources["ToolTipForeground"] = resources["Ink"];
            resources["ToolTipBorderBrush"] = resources["Hairline"];
            resources["ToolTipBorderThemeThickness"] = new Thickness(1);
            resources["ToolTipBorderThemePadding"] = new Thickness(8, 4);
            resources["ToolTipContentThemeFontSize"] = 11d;
            var panelColor = Color.Parse(colors[4]);
            resources["SearchSurface"] = new SolidColorBrush(Color.FromArgb(232, panelColor.R, panelColor.G, panelColor.B));
        }
    }
}
