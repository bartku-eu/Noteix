using Noteix.Core;
using Noteix.Desktop.ViewModels;

namespace Noteix.Core.Tests;

public sealed class FoundationTests
{
    [Fact] public void ClosingLastTabCreatesHome()
    {
        var vm = new MainWindowViewModel();
        var previous = vm.SelectedWorkspace;
        vm.CloseWorkspaceCommand.Execute(previous);
        Assert.Single(vm.Workspaces);
        Assert.NotSame(previous, vm.SelectedWorkspace);
        Assert.Same(vm.Workspaces[0], vm.SelectedWorkspace);
    }
    [Fact] public void ClosingBackgroundTabPreservesSelection()
    {
        var vm = new MainWindowViewModel();
        var first = vm.SelectedWorkspace;
        vm.AddWorkspaceCommand.Execute(null);
        var active = vm.SelectedWorkspace;
        vm.CloseWorkspaceCommand.Execute(first);
        Assert.Same(active, vm.SelectedWorkspace);
    }
    [Fact] public void ClosingActiveTabSelectsNeighbour()
    {
        var vm = new MainWindowViewModel();
        var first = vm.SelectedWorkspace;
        vm.AddWorkspaceCommand.Execute(null);
        vm.CloseWorkspaceCommand.Execute(vm.SelectedWorkspace);
        Assert.Same(first, vm.SelectedWorkspace);
    }
    [Fact] public void DuplicateTitlesHaveDistinctIdentity()
    {
        var vm = new MainWindowViewModel();
        vm.AddWorkspaceCommand.Execute(null);
        Assert.Equal(vm.Workspaces[0].Title, vm.Workspaces[1].Title);
        Assert.NotSame(vm.Workspaces[0], vm.Workspaces[1]);
    }
    [Theory]
    [InlineData(AppTheme.System)] [InlineData(AppTheme.Light)] [InlineData(AppTheme.Dark)]
    public void ThemeSurvivesRestart(AppTheme theme)
    {
        WithTemporaryPath(path =>
        {
            new SettingsStore(path).Save(new() { Theme = theme });
            Assert.Equal(theme, new SettingsStore(path).Load().Theme);
        });
    }
    [Theory] [InlineData("{")] [InlineData("null")] [InlineData("{\"Theme\":99}")]
    public void InvalidSettingsUseDefaults(string json)
    {
        WithTemporaryPath(path => { File.WriteAllText(path, json); Assert.Equal(AppTheme.System, new SettingsStore(path).Load().Theme); });
    }
    [Fact] public void MissingSettingsUseDefaults() => WithTemporaryPath(path => Assert.Equal(AppTheme.System, new SettingsStore(path).Load().Theme));
    [Fact] public void SaveReplacesExistingSettings() => WithTemporaryPath(path =>
    {
        var store = new SettingsStore(path);
        store.Save(new() { Theme = AppTheme.Dark });
        store.Save(new() { Theme = AppTheme.Light });
        Assert.Equal(AppTheme.Light, store.Load().Theme);
        Assert.Single(Directory.GetFiles(Path.GetDirectoryName(path)!));
    });
    private static void WithTemporaryPath(Action<string> action)
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(directory);
        try { action(Path.Combine(directory, "settings.json")); }
        finally { Directory.Delete(directory, true); }
    }
}
