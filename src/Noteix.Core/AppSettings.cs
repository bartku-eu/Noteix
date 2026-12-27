using System.Text.Json;
using System.Text.Json.Serialization;

namespace Noteix.Core;

public enum AppTheme { System, Light, Dark }
public enum AppPalette { Default, Graphite, Ocean, Plum, Sand }
public sealed record AppSettings
{
    public AppTheme Theme { get; init; } = AppTheme.System;
    public AppPalette Palette { get; init; }
    public double HorizontalScrollSpeed { get; init; } = 3;
    public bool ToolbarIconsOnly { get; init; }
    public string FontFamily { get; init; } = "Consolas, DejaVu Sans Mono, monospace";
    public double FontSize { get; init; } = 14;
    public string[] RecentFiles { get; init; } = [];
    public string[] RecentFolders { get; init; } = [];
    public bool RestoreSession { get; init; } = true;
    public bool RecoveryEnabled { get; init; } = true;
    public bool MonitorFiles { get; init; } = true;
    public bool AutoReloadCleanFiles { get; init; } = true;
    public bool Minimap { get; init; }
    public bool WordWrap { get; init; }
    public bool? LineNumbers { get; init; }
    public bool ShowIndentGuides { get; init; } = true;
    public bool ShowWhitespace { get; init; }
    public bool TrimTrailingWhitespaceOnSave { get; init; }
}

public sealed class SettingsStore(string path)
{
    public string DirectoryPath => Path.GetDirectoryName(Path.GetFullPath(path))!;
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true, Converters = { new JsonStringEnumConverter() } };
    public AppSettings Load()
    {
        try
        {
            var settings = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(path), Options);
            return settings is not null && Enum.IsDefined(settings.Theme) ? settings with
            {
                Palette = Enum.IsDefined(settings.Palette) ? settings.Palette : AppPalette.Default,
                HorizontalScrollSpeed = double.IsFinite(settings.HorizontalScrollSpeed) ? Math.Clamp(settings.HorizontalScrollSpeed, 1, 8) : 3,
                RecentFiles = settings.RecentFiles?.Where(p => !string.IsNullOrWhiteSpace(p)).Take(10).ToArray() ?? [],
                RecentFolders = settings.RecentFolders?.Where(p => !string.IsNullOrWhiteSpace(p)).Take(10).ToArray() ?? [],
                FontFamily = string.IsNullOrWhiteSpace(settings.FontFamily) ? "Consolas, DejaVu Sans Mono, monospace" : settings.FontFamily,
                FontSize = double.IsFinite(settings.FontSize) ? Math.Clamp(settings.FontSize, 8, 40) : 14
            } : new();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or JsonException) { return new(); }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        var temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(settings, Options));
            File.Move(temporary, path, true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}
