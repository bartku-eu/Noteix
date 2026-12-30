using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;

namespace Noteix.Core.Tests;

public sealed class AboutPanelTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-about-" + Guid.NewGuid());
        public MainWindow Window { get; }
        public Fixture(AppTheme theme = AppTheme.Light)
        {
            Directory.CreateDirectory(Root);
            var store = new SettingsStore(Path.Combine(Root, "settings.json"));
            store.Save(new AppSettings { Theme = theme, RestoreSession = false });
            Window = new MainWindow(store) { DataContext = new MainWindowViewModel() };
            Window.Show();
            Pump(Window);
        }
        public static void Pump(TopLevel top)
        {
            for (var i = 0; i < 4; i++) { top.UpdateLayout(); Dispatcher.UIThread.RunJobs(); }
            top.UpdateLayout();
        }
        public NoteixDialog OpenAbout()
        {
            UiMenu.Invoke(Window, "O aplikacji…");
            Pump(Window);
            var dialog = Assert.IsType<NoteixDialog>(Assert.Single(Window.OwnedWindows));
            Pump(dialog);
            return dialog;
        }
        public void Dispose()
        {
            foreach (var dialog in Window.OwnedWindows.ToArray()) dialog.Close();
            Window.Close();
            Directory.Delete(Root, true);
        }
    }

    private static string? Texts(Visual root) => string.Join("\n", root.GetVisualDescendants().OfType<TextBlock>().Select(t => t.Text));

    [AvaloniaFact]
    public void AboutDialogShowsBuildMetadataCreatorLinksAndInactiveSocialSlots()
    {
        var pl = CultureInfo.GetCultureInfo("pl-PL");
        var previousUi = CultureInfo.CurrentUICulture;
        var previous = CultureInfo.CurrentCulture;
        CultureInfo.CurrentUICulture = pl; CultureInfo.CurrentCulture = pl;
        try
        {
            using var f = new Fixture();
            f.OpenAbout();
            var dialog = Assert.Single(f.Window.OwnedWindows);
            Assert.Equal("O aplikacji", dialog.Title);
            Assert.True(dialog.CanResize);
            Assert.NotNull(dialog.GetVisualDescendants().OfType<ScrollViewer>().FirstOrDefault());
            var panel = Assert.Single(dialog.GetVisualDescendants().OfType<AboutPanel>());
            var version = panel.FindControl<TextBlock>("VersionValue")!;
            var build = panel.FindControl<TextBlock>("BuildValue")!;
            Assert.Equal(BuildInfo.Phase, version.Text);
            Assert.Equal(BuildInfo.BuildId, build.Text);
            Assert.NotEqual(BuildInfo.Display, version.Text);
            Assert.Equal("Wersja", panel.FindControl<TextBlock>("VersionLabel")!.Text);
            Assert.Equal("Build", panel.FindControl<TextBlock>("BuildLabel")!.Text);
            Assert.Equal("Twórca", panel.FindControl<TextBlock>("CreatorLabel")!.Text);
            Assert.Equal("BARTKU.EU", panel.FindControl<TextBlock>("CreatorValue")!.Text);
            Assert.Equal($"© {DateTime.Now.Year} BARTKU.EU", panel.FindControl<TextBlock>("CopyrightText")!.Text);
            Assert.False(string.IsNullOrWhiteSpace(panel.FindControl<TextBlock>("AppDescription")!.Text));
            var allText = Texts(panel) ?? "";
            Assert.DoesNotContain("· Build", allText);
            Assert.DoesNotContain("BARTKU DEV STUDIO", allText, StringComparison.OrdinalIgnoreCase);

            var website = panel.FindControl<Button>("WebsiteLink")!;
            var github = panel.FindControl<Button>("GitHubLink")!;
            Assert.Equal(AboutLocalization.WebsiteUrl, website.Tag);
            Assert.Equal(AboutLocalization.GitHubUrl, github.Tag);
            Assert.Equal("Strona internetowa", panel.FindControl<TextBlock>("WebsiteText")!.Text);
            Assert.Equal("GitHub", panel.FindControl<TextBlock>("GitHubText")!.Text);
            Assert.Equal("Strona internetowa", AutomationProperties.GetName(website));
            Assert.Equal("GitHub", AutomationProperties.GetName(github));
            Assert.Contains(AboutLocalization.WebsiteUrl, ToolTip.GetTip(website) as string);
            Assert.Contains(AboutLocalization.GitHubUrl, ToolTip.GetTip(github) as string);
            Assert.True(website.Focusable && github.Focusable);
            Assert.NotEmpty(website.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>());
            Assert.NotEmpty(github.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Path>());

            var facebook = panel.FindControl<Border>("FacebookSlot")!;
            var x = panel.FindControl<Border>("XSlot")!;
            Assert.Equal("wkrótce", panel.FindControl<TextBlock>("FacebookStatus")!.Text);
            Assert.Equal("wkrótce", panel.FindControl<TextBlock>("XStatus")!.Text);
            Assert.Empty(facebook.GetVisualDescendants().OfType<Button>());
            Assert.Empty(x.GetVisualDescendants().OfType<Button>());
            Assert.Contains("wkrótce", AutomationProperties.GetName(facebook));
            Assert.Contains("wkrótce", AutomationProperties.GetName(x));
            var links = Assert.IsType<StackPanel>(website.Parent);
            var order = new Control[] { website, github, facebook, x }.Select(c => links.Children.IndexOf(c)).ToArray();
            Assert.Equal(order.OrderBy(v => v).ToArray(), order);
            Assert.Equal(new Control[] { website, github, facebook, x }, order.Select(i => links.Children[i]).ToArray());

            var buttons = dialog.GetVisualDescendants().OfType<Button>().ToArray();
            Assert.DoesNotContain(buttons, b => b.Content as string is "Repozytorium na GitHub" or "Instagram" or "Wsparcie" or "Zamknij" or "Close");
        }
        finally { CultureInfo.CurrentUICulture = previousUi; CultureInfo.CurrentCulture = previous; }
    }

    [AvaloniaFact]
    public void AboutPanelHasPolishAndEnglishCopy()
    {
        var panel = new AboutPanel();
        panel.ApplyCulture(CultureInfo.GetCultureInfo("pl-PL"));
        Assert.Equal("Wersja", panel.FindControl<TextBlock>("VersionLabel")!.Text);
        Assert.Equal("Twórca", panel.FindControl<TextBlock>("CreatorLabel")!.Text);
        Assert.Equal("Strona internetowa", panel.FindControl<TextBlock>("WebsiteText")!.Text);
        Assert.Equal("wkrótce", panel.FindControl<TextBlock>("FacebookStatus")!.Text);
        panel.ApplyCulture(CultureInfo.GetCultureInfo("en-US"));
        Assert.Equal("Version", panel.FindControl<TextBlock>("VersionLabel")!.Text);
        Assert.Equal("Build", panel.FindControl<TextBlock>("BuildLabel")!.Text);
        Assert.Equal("Creator", panel.FindControl<TextBlock>("CreatorLabel")!.Text);
        Assert.Equal("Website", panel.FindControl<TextBlock>("WebsiteText")!.Text);
        Assert.Equal("GitHub", panel.FindControl<TextBlock>("GitHubText")!.Text);
        Assert.Equal("Coming soon", panel.FindControl<TextBlock>("FacebookStatus")!.Text);
        Assert.Equal("Coming soon", panel.FindControl<TextBlock>("XStatus")!.Text);
        Assert.StartsWith("A simple, modern text editor", panel.FindControl<TextBlock>("AppDescription")!.Text);
        Assert.StartsWith("Open https://bartku.eu", ToolTip.GetTip(panel.FindControl<Button>("WebsiteLink")!) as string);
        var english = AboutLocalization.For(CultureInfo.GetCultureInfo("en-US"));
        Assert.Equal("About", english.DialogTitle);
        var polish = AboutLocalization.For(CultureInfo.GetCultureInfo("pl-PL"));
        Assert.Equal("O aplikacji", polish.DialogTitle);
    }

    [AvaloniaFact]
    public void AboutPanelUsesWideTwoPaneLayoutAndStacksBelow560Dip()
    {
        var pl = CultureInfo.GetCultureInfo("pl-PL");
        var previousUi = CultureInfo.CurrentUICulture;
        CultureInfo.CurrentUICulture = pl;
        try
        {
            using var f = new Fixture();
            f.OpenAbout();
            var dialog = Assert.Single(f.Window.OwnedWindows);
            var panel = Assert.Single(dialog.GetVisualDescendants().OfType<AboutPanel>());
            var appPane = panel.FindControl<Border>("AppPane")!;
            var creatorPane = panel.FindControl<Border>("CreatorPane")!;
            var separator = panel.FindControl<Border>("PaneSeparator")!;
            var logo = panel.FindControl<Image>("AppLogo")!;
            Assert.True(panel.Bounds.Width >= AboutPanel.CompactBreakpoint);
            Assert.Equal(0, Grid.GetColumn(appPane));
            Assert.Equal(2, Grid.GetColumn(creatorPane));
            Assert.Equal(1, Grid.GetColumn(separator));
            Assert.Equal(0, Grid.GetRow(appPane));
            Assert.InRange(separator.Bounds.Width, 0.5, 1.5);
            Assert.True(separator.Bounds.Height > 200);
            Assert.Equal(new Thickness(24, 20), appPane.Padding);
            Assert.Equal(new Thickness(24, 20), creatorPane.Padding);
            Assert.Equal(56, logo.Width);
            var wideAppRight = appPane.TranslatePoint(new Point(appPane.Bounds.Width, 0), panel)!.Value.X;
            var wideCreatorLeft = creatorPane.TranslatePoint(default, panel)!.Value.X;
            Assert.InRange(wideCreatorLeft - wideAppRight, -1, 2);

            dialog.Width = 460;
            Fixture.Pump(dialog);
            Assert.True(panel.Bounds.Width < AboutPanel.CompactBreakpoint);
            Assert.Equal(0, Grid.GetColumn(appPane)); Assert.Equal(0, Grid.GetRow(appPane));
            Assert.Equal(0, Grid.GetColumn(creatorPane)); Assert.Equal(2, Grid.GetRow(creatorPane));
            Assert.Equal(0, Grid.GetColumn(separator)); Assert.Equal(1, Grid.GetRow(separator));
            Assert.InRange(separator.Bounds.Height, 0.5, 1.5);
            Assert.True(separator.Bounds.Width > 200);
            Assert.Equal(new Thickness(16), appPane.Padding);
            Assert.Equal(new Thickness(16), creatorPane.Padding);
            Assert.Equal(48, logo.Width);
            Assert.Equal(0, panel.FindControl<Border>("Card")!.MinHeight);
            var compactAppBottom = appPane.TranslatePoint(new Point(0, appPane.Bounds.Height), panel)!.Value.Y;
            var compactCreatorTop = creatorPane.TranslatePoint(default, panel)!.Value.Y;
            Assert.InRange(compactCreatorTop - compactAppBottom, 0, 2);
        }
        finally { CultureInfo.CurrentUICulture = previousUi; }
    }
}
