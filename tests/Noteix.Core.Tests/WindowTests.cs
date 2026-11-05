using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;

[assembly: AvaloniaTestApplication(typeof(Noteix.Core.Tests.TestAppBuilder))]

namespace Noteix.Core.Tests;
public static class TestAppBuilder
{
    public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}

public sealed class WindowTests
{
    private static MainWindow CreateWindow() => new(new SettingsStore(Path.Combine(Path.GetTempPath(), "Noteix-absent-" + Guid.NewGuid(), "settings.json"))) { DataContext = new MainWindowViewModel() };

    [AvaloniaFact]
    public void KeyboardShortcutsAddSwitchAndCloseTabs()
    {
        var window = CreateWindow();
        window.Show();
        try
        {
            var vm = (MainWindowViewModel)window.DataContext!;
            var first = vm.SelectedWorkspace;
            window.KeyPressQwerty(PhysicalKey.T, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.T, RawInputModifiers.Control);
            Assert.Equal(2, vm.Workspaces.Count);
            window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.Control);
            Assert.Same(first, vm.SelectedWorkspace);
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            Assert.Single(vm.Workspaces);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(100)] [InlineData(125)] [InlineData(150)] [InlineData(200)]
    public void WindowControlsRemainInsideLogicalViewport(int scalePercent)
    {
        var window = CreateWindow();
        window.Show();
        try
        {
            // Logical viewports for a 1280x800 display; this does not emulate native DPI rendering.
            window.Width = 1280d * 100 / scalePercent;
            window.Height = 800d * 100 / scalePercent;
            var vm = (MainWindowViewModel)window.DataContext!;
            for (var i = 0; i < 20; i++) vm.AddWorkspaceCommand.Execute(null);
            window.UpdateLayout();
            Dispatcher.UIThread.RunJobs();
            var maximize = window.FindControl<Button>("MaximizeButton")!;
            var point = maximize.TranslatePoint(default, window)!.Value;
            Assert.True(point.X >= 0);
            Assert.True(point.X + maximize.Bounds.Width <= window.ClientSize.Width + 1);
            Assert.True(maximize.Bounds.Height >= 40);
            Assert.True(window.FindControl<ListBox>("WorkspaceList")!.Bounds.Width < window.ClientSize.Width);
        }
        finally { window.Close(); }
    }

    [AvaloniaFact]
    public void SettingsApplyImmediatelyAndSurviveWindowRecreation()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-ui-test-" + Guid.NewGuid());
        var store = new SettingsStore(Path.Combine(directory, "settings.json"));
        var window = new MainWindow(store) { DataContext = new MainWindowViewModel() };
        window.Show();
        try
        {
            var button = window.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "⚙");
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var dialog = Assert.Single(window.OwnedWindows);
            var combo = Assert.Single(dialog.GetVisualDescendants().OfType<ComboBox>());
            combo.SelectedIndex = 2;
            Assert.Equal(Avalonia.Styling.ThemeVariant.Dark, Application.Current!.RequestedThemeVariant);
            Assert.Equal(AppTheme.Dark, store.Load().Theme);
            dialog.Close();
            window.Close();
            var restored = new MainWindow(new SettingsStore(Path.Combine(directory, "settings.json")));
            Assert.Equal(Avalonia.Styling.ThemeVariant.Dark, Application.Current.RequestedThemeVariant);
            restored.Close();
        }
        finally
        {
            window.Close();
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    [AvaloniaFact]
    public void AboutDialogShowsBuildVersion()
    {
        var window = CreateWindow();
        window.Show();
        try
        {
            var button = window.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "ⓘ");
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            var dialog = Assert.Single(window.OwnedWindows);
            var version = typeof(MainWindow).Assembly.GetCustomAttributes(typeof(System.Reflection.AssemblyInformationalVersionAttribute), false).Cast<System.Reflection.AssemblyInformationalVersionAttribute>().Single().InformationalVersion.Split('+')[0];
            Assert.Contains(dialog.GetVisualDescendants().OfType<TextBlock>(), t => t.Text == $"Wersja {version}");
            dialog.Close();
        }
        finally { window.Close(); }
    }
}

