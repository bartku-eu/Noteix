using System.Reflection;

namespace Noteix.Desktop;

/// <summary>Exposes the lifecycle phase and date-based Build ID to the UI.</summary>
public static class BuildInfo
{
    public static string Phase => Metadata("BuildPhase") ?? "RC";
    public static string BuildId => Metadata("BuildId") ?? "unallocated";
    public static string Display => $"{Phase} · Build {BuildId}";
    private static string? Metadata(string key) => typeof(BuildInfo).Assembly.GetCustomAttributes<AssemblyMetadataAttribute>().FirstOrDefault(a => a.Key == key)?.Value;
}
