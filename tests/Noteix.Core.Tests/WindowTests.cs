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
    public async Task KeyboardShortcutsAddSwitchAndCloseTabs()
    {
        var window = CreateWindow();
        window.Show();
        try
        {
            var vm = (MainWindowViewModel)window.DataContext!;
            window.KeyPressQwerty(PhysicalKey.N, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.N, RawInputModifiers.Control);
            var document = vm.SelectedWorkspace!;
            Assert.False(document.IsHome);
            window.KeyPressQwerty(PhysicalKey.T, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.T, RawInputModifiers.Control);
            Assert.Equal(2, vm.Workspaces.Count);
            Assert.True(vm.SelectedWorkspace!.IsHome);
            window.KeyPressQwerty(PhysicalKey.Tab, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.Tab, RawInputModifiers.Control);
            Assert.Same(document, vm.SelectedWorkspace);
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            for (var i = 0; i < 100 && vm.Workspaces.Count != 1; i++) await Task.Delay(10);
            Assert.True(window.IsVisible);
            Assert.Single(vm.Workspaces);
            Assert.True(vm.SelectedWorkspace!.IsHome);
        }
        finally { window.Close(); }
    }

    [AvaloniaTheory]
    [InlineData(100)]
    [InlineData(125)]
    [InlineData(150)]
    [InlineData(200)]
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
            Assert.True(maximize.Bounds.Height >= 30);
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
            UiMenu.Invoke(window, "Ustawienia…");
            var dialog = Assert.Single(window.OwnedWindows);
            var combo = dialog.GetVisualDescendants().OfType<ComboBox>().Single(c => c.Name == "ThemeChoice");
            combo.SelectedIndex = 2;
            Assert.Equal(AppTheme.System, store.Load().Theme);
            dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "ApplyThemeButton")
                .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(Avalonia.Styling.ThemeVariant.Dark, Application.Current!.RequestedThemeVariant);
            Assert.Equal(AppTheme.Dark, store.Load().Theme);
            dialog.Close();
            var pane = window.FindControl<DocumentPane>("DocumentView")!;
            pane.SetFont("Consolas", 18);
            pane.ToggleWrap();
            window.Close();
            var restored = new MainWindow(new SettingsStore(Path.Combine(directory, "settings.json")));
            Assert.Equal(Avalonia.Styling.ThemeVariant.Dark, Application.Current.RequestedThemeVariant);
            Assert.Equal(18, restored.FindControl<DocumentPane>("DocumentView")!.Editor.FontSize);
            Assert.True(restored.FindControl<DocumentPane>("DocumentView")!.Editor.WordWrap);
            restored.Close();
        }
        finally
        {
            window.Close();
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    [AvaloniaFact]
    public async Task EditingAndSavingExistingUnicodePathPreservesEncoding()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-ui-" + Guid.NewGuid()); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "żółte notatki.txt");
        await File.WriteAllBytesAsync(path, TextCodec.Encode("Pierwszy\r\n", TextEncoding.Utf16LE));
        var window = CreateWindow(); window.Show();
        var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            await window.OpenPathAsync(path);
            Assert.Single(vm.Workspaces);
            var pane = window.FindControl<DocumentPane>("DocumentView")!;
            Assert.False(pane.Editor.ShowLineNumbers);
            pane.Editor.Document.Insert(pane.Editor.Document.TextLength, "Zażółć\r\n");
            Assert.Contains("•", vm.SelectedWorkspace!.Title);
            window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.S, RawInputModifiers.Control);
            for (var i = 0; i < 100 && vm.SelectedWorkspace.Buffer!.IsModified; i++) await Task.Delay(10);
            Assert.False(vm.SelectedWorkspace.Buffer!.IsModified);
            Assert.Equal(TextCodec.Encode("Pierwszy\r\nZażółć\r\n", TextEncoding.Utf16LE), await File.ReadAllBytesAsync(path));
            await window.OpenPathAsync(path); Assert.Single(vm.Workspaces);
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); Directory.Delete(directory, true); }
    }

    [AvaloniaFact]
    public async Task ClosingDirtyTabCanBeCancelledOrDiscarded()
    {
        var window = CreateWindow(); window.Show();
        var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            window.KeyPressQwerty(PhysicalKey.N, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.N, RawInputModifiers.Control);
            Assert.Single(vm.Workspaces);
            var original = vm.SelectedWorkspace!;
            original.Buffer!.Document.Text = "Niezapisany tekst";
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            var dialog = Assert.Single(window.OwnedWindows);
            dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Anuluj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(20);
            Assert.Same(original, vm.SelectedWorkspace);
            Assert.True(original.Buffer.IsModified);
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control);
            window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            dialog = Assert.Single(window.OwnedWindows);
            dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Nie zapisuj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            for (var i = 0; i < 100 && !vm.SelectedWorkspace!.IsHome; i++) await Task.Delay(10);
            Assert.True(window.IsVisible);
            Assert.True(vm.SelectedWorkspace!.IsHome);
            Assert.NotSame(original, vm.SelectedWorkspace);
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); }
    }

    [AvaloniaFact]
    public async Task NativeDialogCloseCancelsApplicationExit()
    {
        var window = CreateWindow(); window.Show(); var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            vm.OpenDocument(new Noteix.Editor.DocumentBuffer()); vm.SelectedWorkspace!.Buffer!.Document.Text = "keep";
            window.Close(); Assert.True(window.IsVisible);
            Assert.Single(window.OwnedWindows).Close(); await Task.Delay(20);
            Assert.True(window.IsVisible); Assert.Equal("keep", vm.SelectedWorkspace.Buffer.Document.Text);
            window.Close();
            Assert.Single(window.OwnedWindows).GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Nie zapisuj").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await Task.Delay(20); Assert.False(window.IsVisible);
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); }
    }

    [AvaloniaFact]
    public async Task SavingFromClosePromptWritesBeforeClosingTab()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-ui-" + Guid.NewGuid()); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "close.txt"); await File.WriteAllTextAsync(path, "before");
        var window = CreateWindow(); window.Show(); var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            await window.OpenPathAsync(path); vm.SelectedWorkspace!.Buffer!.Document.Text = "saved on close";
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control); window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            Assert.Single(window.OwnedWindows).GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Zapisz").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            for (var i = 0; i < 100 && !vm.SelectedWorkspace!.IsHome; i++) await Task.Delay(10);
            Assert.True(window.IsVisible);
            Assert.True(vm.SelectedWorkspace!.IsHome);
            Assert.Equal("saved on close", await File.ReadAllTextAsync(path));
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); Directory.Delete(directory, true); }
    }

    [AvaloniaFact]
    public async Task ConflictDuringCloseKeepsDirtyDocumentOpen()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-ui-" + Guid.NewGuid()); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "conflict.txt"); await File.WriteAllTextAsync(path, "before");
        var window = CreateWindow(); window.Show(); var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            await window.OpenPathAsync(path); var original = vm.SelectedWorkspace!; original.Buffer!.Document.Text = "mine";
            await File.WriteAllTextAsync(path, "external");
            window.KeyPressQwerty(PhysicalKey.W, RawInputModifiers.Control); window.KeyReleaseQwerty(PhysicalKey.W, RawInputModifiers.Control);
            Assert.Single(window.OwnedWindows).GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "Zapisz").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            for (var i = 0; i < 100 && !window.OwnedWindows.Any(w => w.Title == "Nie udało się wykonać operacji"); i++) await Task.Delay(10);
            var error = Assert.Single(window.OwnedWindows);
            Assert.Equal("Nie udało się wykonać operacji", error.Title); error.Close(); await Task.Delay(20);
            Assert.Same(original, vm.SelectedWorkspace); Assert.True(original.Buffer.IsModified);
            Assert.Equal("external", await File.ReadAllTextAsync(path));
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); Directory.Delete(directory, true); }
    }

    [AvaloniaFact]
    public async Task SwitchingDocumentsPreservesUndoAndCursor()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Noteix-ui-" + Guid.NewGuid()); Directory.CreateDirectory(directory);
        var path = Path.Combine(directory, "example.cs"); await File.WriteAllTextAsync(path, "class Example {}\n");
        var window = CreateWindow(); window.Show(); var vm = (MainWindowViewModel)window.DataContext!;
        try
        {
            await window.OpenPathAsync(path);
            var first = vm.SelectedWorkspace;
            var pane = window.FindControl<DocumentPane>("DocumentView")!;
            Assert.True(pane.Editor.ShowLineNumbers); Assert.Equal("source.cs", pane.GrammarScope);
            pane.Editor.Document.Insert(0, "// change\n"); pane.Editor.CaretOffset = 5;
            vm.OpenDocument(new Noteix.Editor.DocumentBuffer());
            vm.SelectedWorkspace = first;
            Assert.Equal(5, pane.Editor.CaretOffset); Assert.StartsWith("// change", pane.Editor.Text);
            pane.Editor.Undo(); Assert.False(first!.Buffer!.IsModified);
        }
        finally { foreach (var workspace in vm.Workspaces) workspace.Buffer = null; window.Close(); Directory.Delete(directory, true); }
    }

    [AvaloniaFact]
    public void AboutDialogShowsBuildVersion()
    {
        var window = CreateWindow();
        window.Show();
        try
        {
            UiMenu.Invoke(window, "O aplikacji…");
            var dialog = Assert.Single(window.OwnedWindows);
            var panel = Assert.Single(dialog.GetVisualDescendants().OfType<AboutPanel>());
            Assert.Equal(Noteix.Desktop.BuildInfo.Phase, panel.FindControl<TextBlock>("VersionValue")!.Text);
            Assert.Equal(Noteix.Desktop.BuildInfo.BuildId, panel.FindControl<TextBlock>("BuildValue")!.Text);
            Assert.DoesNotContain(dialog.GetVisualDescendants().OfType<Button>(), b => b.Content as string is "Zamknij" or "Close");
            dialog.Close();
        }
        finally { window.Close(); }
    }
}
