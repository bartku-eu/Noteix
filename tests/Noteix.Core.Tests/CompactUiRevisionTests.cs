using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;
using ShapePath = Avalonia.Controls.Shapes.Path;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Headless.XUnit;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Media.Transformation;
using Avalonia.Styling;
using Avalonia.Threading;
using Avalonia.VisualTree;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;
using TextMateSharp.Grammars;
namespace Noteix.Core.Tests;

/// <summary>Compact bars, themed dialog chrome and palette-aware menus introduced after 0.7.0-rc.2.</summary>
public sealed class CompactUiRevisionTests
{
    private sealed class Fixture : IDisposable
    {
        public string Root { get; } = Path.Combine(Path.GetTempPath(), "Noteix-compact-" + Guid.NewGuid());
        public SettingsStore Store { get; }
        public MainWindow Window { get; }
        public MainWindowViewModel VM { get; } = new();
        public DocumentPane Left => Window.FindControl<DocumentPane>("DocumentView")!;
        public Fixture(AppSettings? settings = null)
        {
            Directory.CreateDirectory(Root); Store = new(Path.Combine(Root, "settings.json"));
            if (settings is not null) Store.Save(settings);
            Window = new MainWindow(Store) { DataContext = VM }; Window.Show();
        }
        public DocumentBuffer Buffer(string name, string text) => new(new LoadedText(Path.Combine(Root, name), new(text, TextEncoding.Utf8, false, LineEnding.Lf), "hash"));
        public void Pump() { Window.UpdateLayout(); Dispatcher.UIThread.RunJobs(); Window.UpdateLayout(); }
        public void Dispose()
        {
            foreach (var dialog in Window.OwnedWindows.ToArray()) dialog.Close();
            foreach (var workspace in VM.Workspaces.ToArray()) VM.CloseWorkspaceCommand.Execute(workspace);
            Window.Close(); Directory.Delete(Root, true);
        }
    }

    private static Rect VisualGlyphBounds(ShapePath path, Visual relativeTo)
    {
        var gb = path.RenderedGeometry?.Bounds ?? path.Data!.Bounds;
        var p0 = path.TranslatePoint(new Point(gb.X, gb.Y), relativeTo)!.Value;
        var p1 = path.TranslatePoint(new Point(gb.X + gb.Width, gb.Y + gb.Height), relativeTo)!.Value;
        return new Rect(p0, p1);
    }
    private static Point VisualGlyphCentre(ShapePath path, Visual relativeTo)
    {
        var b = VisualGlyphBounds(path, relativeTo);
        return new Point(b.X + b.Width / 2, b.Y + b.Height / 2);
    }

    [AvaloniaFact] public void HomeActionTilesUseTenDipRadiusAndKeepSizeAndPadding()
    {
        using var f = new Fixture(); f.Pump();
        var tiles = f.Window.FindControl<ScrollViewer>("HomeView")!
            .GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("tile")).ToArray();
        Assert.Equal(3, tiles.Length);
        var row = Assert.IsType<Grid>(tiles[0].Parent);
        Assert.InRange(tiles.Max(t => t.Bounds.Width) - tiles.Min(t => t.Bounds.Width), 0, 1);
        Assert.InRange(tiles[0].Bounds.Width + tiles[1].Bounds.Width + tiles[2].Bounds.Width + 24, row.Bounds.Width - 1, row.Bounds.Width + 1);
        foreach (var tile in tiles)
        {
            Assert.Equal(new CornerRadius(10), tile.CornerRadius);
            Assert.Equal(64, tile.Bounds.Height, 1);
            Assert.Equal(new Thickness(16, 0), tile.Padding);
            Assert.Equal(new Thickness(0), tile.Margin);
            var text = Assert.Single(tile.GetVisualDescendants().OfType<TextBlock>());
            Assert.Equal(TextWrapping.NoWrap, text.TextWrapping);
            var content = Assert.IsType<StackPanel>(tile.Content);
            Assert.Equal(Orientation.Horizontal, content.Orientation);
            var border = tile.GetVisualDescendants().OfType<Border>().Single(b => b.Name == "TileBorder");
            Assert.Equal(new CornerRadius(10), border.CornerRadius);
        }
    }

    [AvaloniaFact] public void TitleBarBrandIsCompact()
    {
        using var f = new Fixture(); f.Pump();
        var layout = Assert.IsType<Grid>(f.Window.FindControl<Grid>("WindowLayout"));
        var title = Assert.IsType<Border>(layout.Children[0]);
        Assert.Equal(36, layout.RowDefinitions[0].Height.Value);
        var appMenu = f.Window.FindControl<Button>("AppMenuButton")!;
        Assert.Equal(22, appMenu.GetVisualDescendants().OfType<Image>().Single().Width);
        Assert.Equal(22, appMenu.GetVisualDescendants().OfType<Image>().Single().Height);
        Assert.Empty(appMenu.GetVisualDescendants().OfType<TextBlock>());
        Assert.Equal("Noteix", ToolTip.GetTip(appMenu) as string);
        Assert.Equal(44, appMenu.Width);
        Assert.Equal(32, appMenu.Bounds.Height);
        Assert.Equal(new CornerRadius(8), appMenu.CornerRadius);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)appMenu.Background!).Color);
        var ink = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["Ink"]!).Color;
        Assert.Equal(ink, ((ISolidColorBrush)appMenu.Foreground!).Color);
    }

    [AvaloniaFact]
    public void TitleBarLogoOnlyAndUndoRedoAreFirstInTheActionSection()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var app = f.Window.FindControl<Button>("AppMenuButton")!;
        var appRight = app.TranslatePoint(new Point(app.Bounds.Width, 0), f.Window)!.Value.X;
        var topbar = f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("topbar") && b.IsEffectivelyVisible)
            .OrderBy(b => b.TranslatePoint(default, f.Window)!.Value.X).ToArray();
        Assert.Equal("TopUndoButton", topbar[0].Name);
        Assert.Equal("TopRedoButton", topbar[1].Name);
        Assert.Equal("TopOpenFolderButton", topbar[2].Name);
        var undoLeft = topbar[0].TranslatePoint(default, f.Window)!.Value.X;
        Assert.InRange(undoLeft - appRight, 4, 12);
        foreach (var button in topbar.Where(b => b.Name is not "TopSearchButton"))
            Assert.True(button.TranslatePoint(new Point(button.Bounds.Width, 0), f.Window)!.Value.X <= 360);
    }

    [AvaloniaFact]
    public void BrandLogoSwapsToHamburgerOnHoverAndOpenMenuShowsClickableCloseAction()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        var logo = button.GetVisualDescendants().OfType<Image>().Single();
        var burger = button.GetVisualDescendants().OfType<ShapePath>().Single(p => p.Classes.Contains("brandBurger"));
        Assert.True(logo.IsVisible);
        Assert.False(burger.IsVisible);
        ((Avalonia.Controls.IPseudoClasses)button.Classes).Set(":pointerover", true); f.Pump();
        Assert.False(logo.IsVisible);
        Assert.True(burger.IsVisible);
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var accent = ((SolidColorBrush)light["AccentInk"]!).Color;
        Assert.Equal(accent, ((SolidColorBrush)burger.Stroke!).Color);
        Assert.Equal(14, burger.Bounds.Height);
        var burgerCentre = VisualGlyphCentre(burger, f.Window);
        Assert.InRange(burgerCentre.Y, 17.5, 18.5);
        var logoCentre = logo.TranslatePoint(new Point(logo.Bounds.Width / 2, logo.Bounds.Height / 2), f.Window)!.Value;
        Assert.InRange(Math.Abs(burgerCentre.X - logoCentre.X), 0, 0.5);
        Assert.InRange(Math.Abs(burgerCentre.Y - logoCentre.Y), 0, 0.5);
        ((Avalonia.Controls.IPseudoClasses)button.Classes).Set(":pointerover", false); f.Pump();
        Assert.True(logo.IsVisible);
        Assert.False(burger.IsVisible);

        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var panel = (Border?)typeof(MainWindow).GetField("appMenuPanel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(f.Window);
        var header = Assert.IsType<Grid>(Assert.IsType<Grid>(panel!.Child).Children[0]);
        var headerButton = Assert.IsType<Button>(header.Children[0]);
        Assert.Contains("appMenuClose", headerButton.Classes);
        Assert.Equal("Zamknij menu", ToolTip.GetTip(headerButton) as string);
        var glyph = headerButton.GetVisualDescendants().OfType<ShapePath>().Single();
        var label = headerButton.GetVisualDescendants().OfType<TextBlock>().Single(t => t.Text == "Zamknij menu");
        var glyphCentre = VisualGlyphCentre(glyph, f.Window);
        var titleLogo = button.GetVisualDescendants().OfType<Image>().Single();
        var titleLogoCentre = titleLogo.TranslatePoint(new Point(titleLogo.Bounds.Width / 2, titleLogo.Bounds.Height / 2), f.Window)!.Value;
        Assert.InRange(Math.Abs(glyphCentre.X - titleLogoCentre.X), 0, 0.5);
        Assert.InRange(Math.Abs(glyphCentre.Y - titleLogoCentre.Y), 0, 0.5);
        var iconSlot = glyph.GetVisualAncestors().OfType<Grid>().First(g => g.Width == 22 && g.Height == 22);
        Assert.Equal(22, iconSlot.Bounds.Width, 1);
        Assert.Equal(22, iconSlot.Bounds.Height, 1);
        Assert.Equal(new Thickness(0), headerButton.Padding);
        var closeGrid = Assert.IsType<Grid>(headerButton.Content);
        Assert.Equal(44, closeGrid.ColumnDefinitions[0].Width.Value, 1);
        Assert.Equal(accent, ((SolidColorBrush)glyph.Stroke!).Color);
        Assert.Equal(accent, ((SolidColorBrush)label.Foreground!).Color);
        Assert.True(glyph.Bounds.Width > 0 && label.Bounds.Width > 0);
        var presenter = headerButton.GetVisualDescendants().OfType<ContentPresenter>().First();
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        var centre = headerButton.TranslatePoint(new Point(headerButton.Bounds.Width / 2, headerButton.Bounds.Height / 2), f.Window)!.Value;
        f.Window.MouseMove(centre); f.Pump();
        Assert.True(headerButton.IsPointerOver);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        Assert.NotNull(glyph.Effect);
        Assert.NotNull(label.Effect);
        Assert.IsType<Avalonia.Media.DropShadowEffect>(glyph.Effect);
        Assert.IsType<Avalonia.Media.DropShadowEffect>(label.Effect);
        f.Window.MouseMove(new Point(300, 300)); f.Pump();
        Assert.Null(glyph.Effect);
        Assert.Null(label.Effect);
        headerButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Null(OpenMenuOf(f.Window));
    }

    [AvaloniaFact] public void ApplicationButtonPaintsOnlyOnHoverAndWhenOpen()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var presenter = button.GetVisualDescendants().OfType<ContentPresenter>().First();
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        // Hovering only swaps the logo to a blue hamburger; there is no hover fill.
        ((Avalonia.Controls.IPseudoClasses)button.Classes).Set(":pointerover", true);
        f.Pump();
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        Assert.Empty(button.GetVisualDescendants().OfType<TextBlock>());
        Assert.Equal("Noteix", ToolTip.GetTip(button) as string);
        var accent = ((SolidColorBrush)light["AccentInk"]!).Color;
        var burger = button.GetVisualDescendants().OfType<ShapePath>().Single(p => p.Classes.Contains("brandBurger"));
        Assert.True(burger.IsVisible);
        Assert.Equal(accent, ((SolidColorBrush)burger.Stroke!).Color);
        ((Avalonia.Controls.IPseudoClasses)button.Classes).Set(":pointerover", false);
        f.Pump();
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        // Opening the menu fills the button with the card surface, exactly as before.
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        var card = ((SolidColorBrush)light["CardSurface"]!).Color;
        Assert.Equal(card, ((ISolidColorBrush)presenter.Background!).Color);
        OpenMenuOf(f.Window)?.Close();
        f.Pump();
    }

    [AvaloniaFact] public void ToolBarIconsAndVerticalSpacingAreCompact()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Window.Width = 1280; f.Pump();
        var buttons = f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("topbar") && b.IsEffectivelyVisible).ToArray();
        Assert.True(buttons.Length >= 7);
        Assert.All(buttons, button => Assert.Equal(32, button.Bounds.Height));
        var icons = buttons.SelectMany(b => b.GetVisualDescendants().OfType<ShapePath>()).Where(p => p.Width >= 14).ToArray();
        Assert.NotEmpty(icons);
        Assert.All(icons, icon => Assert.InRange(icon.Width, 14, 20));
    }

    [AvaloniaFact] public void StatusBarIsShorterAndSharesOneBaseline()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        Assert.Equal(26, f.Window.FindControl<Grid>("WindowLayout")!.RowDefinitions[3].Height.Value);
        Assert.Equal(21, f.Left.FindControl<Border>("StatusPanel")!.Height);
        var parts = new Control[]
        {
            f.Left.FindControl<TextBlock>("CaretStatus")!, f.Left.FindControl<Button>("EncodingButton")!,
            f.Left.FindControl<Button>("LinesButton")!, f.Left.FindControl<TextBlock>("LanguageStatus")!,
            f.Left.FindControl<Button>("ZoomButton")!
        };
        var centers = parts.Select(part => part.TranslatePoint(new Point(0, part.Bounds.Height / 2), f.Window)!.Value.Y).ToArray();
        Assert.InRange(centers.Max() - centers.Min(), 0, 1);
        Assert.All(parts.OfType<Button>(), button => Assert.Equal(18, button.Bounds.Height));
    }

    [AvaloniaFact] public void PanelCloseGlyphIsNotClippedAndStaysCentered()
    {
        using var f = new Fixture();
        f.Window.CompareDocuments(f.Buffer("a.txt", "one"), f.Buffer("b.txt", "two")); f.Pump();
        foreach (var header in new[] { "LeftHeader", "RightHeader" })
        {
            var close = f.Window.FindControl<Border>(header)!.GetVisualDescendants().OfType<Button>().Single(b => b.Content as string == "×");
            Assert.Equal(new Thickness(0), close.Padding);
            var glyph = close.GetVisualDescendants().OfType<TextBlock>().Single();
            Assert.True(glyph.Bounds.Height <= close.Bounds.Height + 0.5);
            var center = glyph.TranslatePoint(new Point(0, glyph.Bounds.Height / 2), close)!.Value.Y;
            Assert.InRange(Math.Abs(center - close.Bounds.Height / 2), 0, 1.5);
        }
    }

    [AvaloniaFact] public async Task ComparisonDialogKeepsAppChromeAndAFixedSize()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.txt", "left")); f.Pump();
        f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.IsType<NoteixDialog>(Assert.Single(f.Window.OwnedWindows));
        Assert.Equal(Avalonia.Platform.ExtendClientAreaChromeHints.NoChrome, dialog.ExtendClientAreaChromeHints);
        Assert.False(dialog.CanResize);
        Assert.Equal(SizeToContent.Manual, dialog.SizeToContent);
        Assert.Equal("Porównaj dokumenty", dialog.Title);
        Assert.Equal("Porównaj dokumenty", dialog.FindControl<TextBlock>("DialogTitleText")!.Text);
        Assert.NotNull(dialog.FindControl<Button>("DialogCloseButton"));
        // The body lives below the title bar instead of replacing the whole window content.
        Assert.IsType<Panel>(dialog.Content);
        Assert.IsType<Grid>(dialog.Body.Content);
        dialog.FindControl<Button>("DialogCloseButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(20);
        Assert.Empty(f.Window.OwnedWindows);
        Assert.False(f.VM.SelectedWorkspace!.ComparisonEnabled);
    }

    [AvaloniaFact] public void ComparisonDialogButtonsCarryIconsAndEvenTextPadding()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.txt", "left")); f.Pump();
        f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.IsType<NoteixDialog>(Assert.Single(f.Window.OwnedWindows));
        dialog.UpdateLayout(); Dispatcher.UIThread.RunJobs(); dialog.UpdateLayout();
        var actions = dialog.GetVisualDescendants().OfType<Button>().Where(b => b.Content is string).ToArray();
        Assert.Equal(4, actions.Length);
        Assert.Contains(actions, b => b.Content as string == "Porównaj");
        Assert.Contains(actions, b => b.Content as string == "Anuluj");
        Assert.Equal(2, actions.Count(b => b.Content as string == "Wybierz plik…"));
        foreach (var button in actions)
        {
            Assert.True(button.Padding.Left >= 12 && button.Padding.Right >= 12);
            Assert.True(button.Padding.Top >= 6 && button.Padding.Bottom >= 6);
            Assert.NotNull(button.ContentTemplate);
            var icon = Assert.Single(button.GetVisualDescendants().OfType<ShapePath>());
            Assert.Contains("noteixIcon", icon.Classes);
            Assert.Equal(button.Content as string, Assert.Single(button.GetVisualDescendants().OfType<TextBlock>()).Text);
        }
        dialog.Close();
    }

    [AvaloniaFact] public void EditorMenuItemsHaveIconsAndFollowThePalette()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var menu = f.Window.BuildEditorMenu();
        var items = menu.Items.OfType<MenuItem>().ToArray();
        Assert.Equal(17, items.Length);
        Assert.Contains(items, item => (item.Header as string)?.StartsWith("Szukaj w plikach") == true);
        Assert.Contains(items, item => (item.Header as string)?.StartsWith("Zapisz wszystkie") == true);
        Assert.Contains(items, item => item.Header as string == "Podziel edytor poziomo");
        var sections = items.Where(item => item.Classes.Contains("menuSection")).ToArray();
        Assert.Equal(4, sections.Length);
        Assert.Empty(menu.Items.OfType<Separator>());
        Assert.Equal(["PLIK", "WIDOK", "DOKUMENTY", "EDYTOR"], sections.Select(item => Assert.IsType<TextBlock>(Assert.IsType<Grid>(item.Header).Children[0]).Text ?? "").ToArray());
        var lightResources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var muted = ((SolidColorBrush)lightResources["MutedInk"]!).Color;
        var hairline = ((SolidColorBrush)lightResources["Hairline"]!).Color;
        Assert.All(sections, item =>
        {
            var header = Assert.IsType<Grid>(item.Header);
            var label = Assert.IsType<TextBlock>(header.Children[0]);
            Assert.Equal(9, label.FontSize);
            Assert.Equal(0.6, label.LetterSpacing);
            Assert.Equal(muted, ((SolidColorBrush)label.Foreground!).Color);
            var line = Assert.IsType<Border>(header.Children[1]);
            Assert.Equal(1, line.Height);
            Assert.Equal(new Thickness(8, 0, 0, 0), line.Margin);
            Assert.Equal(hairline, ((SolidColorBrush)line.Background!).Color);
            Assert.Null(item.Icon);
            Assert.Equal(24, item.MinHeight);
        });
        Assert.All(items.Except(sections), item => Assert.IsType<ShapePath>(item.Icon));
        var documents = items.Single(item => item.Header as string == "Dokumenty w tej karcie");
        Assert.All(documents.Items.OfType<MenuItem>(), item => Assert.IsType<ShapePath>(item.Icon));
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            var resources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[variant]!;
            Assert.True(resources.TryGetResource("MenuFlyoutPresenterBackground", variant, out var background));
            Assert.True(resources.TryGetResource("CardSurface", variant, out var surface));
            Assert.Equal(((SolidColorBrush)surface!).Color, ((SolidColorBrush)background!).Color);
            Assert.True(resources.TryGetResource("MenuFlyoutItemBackgroundPointerOver", variant, out var hover));
            Assert.True(resources.TryGetResource("SoftHover", variant, out var soft));
            Assert.Equal(((SolidColorBrush)soft!).Color, ((SolidColorBrush)hover!).Color);
            Assert.True(resources.TryGetResource("ToolTipBackground", variant, out var tipBackground));
            Assert.True(resources.TryGetResource("ToolTipForeground", variant, out var tipForeground));
            Assert.True(resources.TryGetResource("Ink", variant, out var ink));
            Assert.Equal(((SolidColorBrush)surface!).Color, ((SolidColorBrush)tipBackground!).Color);
            Assert.Equal(((SolidColorBrush)ink!).Color, ((SolidColorBrush)tipForeground!).Color);
        }
    }

    [AvaloniaFact] public void ToolBarIconsShareOneCentreLine()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Window.Width = 1280; f.Pump();
        var buttons = f.Window.GetVisualDescendants().OfType<Button>().Where(b => (b.Classes.Contains("topbar") || b.Classes.Contains("tabbar")) && b.IsEffectivelyVisible).ToArray();
        Assert.True(buttons.Length >= 11);
        foreach (var button in buttons)
        {
            var icon = button.GetVisualDescendants().OfType<ShapePath>().OrderByDescending(p => p.Width).First();
            var centre = VisualGlyphCentre(icon, button);
            Assert.InRange(Math.Abs(centre.Y - button.Bounds.Height / 2), 0, 1.5);
            Assert.InRange(Math.Abs(centre.X - button.Bounds.Width / 2), 0, 1.5);
        }
    }

    [AvaloniaFact] public void ApplicationMenuCarriesSettingsAndAbout()
    {
        using var f = new Fixture(); f.Pump();
        var menu = f.Window.BuildEditorMenu();
        var headers = menu.Items.OfType<MenuItem>().Select(i => i.Header switch
        {
            string text => text,
            TextBlock block => block.Text,
            Grid grid => grid.Children.OfType<TextBlock>().FirstOrDefault()?.Text,
            _ => null
        }).ToArray();
        Assert.Contains("PLIK", headers);
        Assert.Contains("WIDOK", headers);
        Assert.Contains("DOKUMENTY", headers);
        Assert.Contains("EDYTOR", headers);
        Assert.DoesNotContain("Ustawienia…", headers);
        Assert.DoesNotContain("O aplikacji…", headers);
        Assert.Equal(new CornerRadius(0), menu.CornerRadius);
        Assert.Equal(new Thickness(0), menu.BorderThickness);
        var frame = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["WindowFrame"]!).Color;
        Assert.Equal(frame, ((SolidColorBrush)menu.BorderBrush!).Color);
        f.Window.FindControl<Button>("AppMenuButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var quick = f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("menuQuick")).Select(b => Avalonia.Automation.AutomationProperties.GetName(b)).ToArray();
        Assert.Contains("Ustawienia", quick);
        Assert.Contains("O aplikacji", quick);
        var panel = (Border?)typeof(MainWindow).GetField("appMenuPanel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(f.Window);
        Assert.NotNull(panel);
        var header = Assert.IsType<Grid>(Assert.IsType<Grid>(panel!.Child).Children[0]);
        var titleBar = Assert.IsType<Border>(f.Window.FindControl<Grid>("WindowLayout")!.Children[0]);
        Assert.Equal(((SolidColorBrush)titleBar.Background!).Color, ((SolidColorBrush)header.Background!).Color);
        Assert.Equal(((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["TabSurface"]!).Color,
            ((SolidColorBrush)header.Background!).Color);
        Assert.Equal(new CornerRadius(7, 0, 12, 0), panel!.CornerRadius);
        Assert.True(panel.ClipToBounds);
        Assert.Equal(new Thickness(0), panel.BorderThickness);
        Assert.Equal(((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["TabSurface"]!).Color, ((SolidColorBrush)panel.Background!).Color);
        Assert.Equal(((SolidColorBrush)menu.Background!).Color, ((SolidColorBrush)panel.Background!).Color);
        var menuFrame = (Border?)typeof(MainWindow).GetField("appMenuFrame", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(f.Window);
        Assert.NotNull(menuFrame);
        Assert.Equal(new CornerRadius(7, 0, 12, 0), menuFrame!.CornerRadius);
        Assert.Equal(new Thickness(0, 0, 1, 1), menuFrame.BorderThickness);
        Assert.Equal(((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["WindowFrame"]!).Color, ((SolidColorBrush)menuFrame.BorderBrush!).Color);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)menuFrame.Background!).Color);
        Assert.False(menuFrame.IsHitTestVisible);
        Assert.Equal(434, menuFrame.Width);
        var root = Assert.IsType<Grid>(panel.Parent);
        Assert.False(root.ClipToBounds);
        Assert.Same(panel, root.Children[0]);
        Assert.Same(menuFrame, root.Children[^1]);
        // The frame sits above the clipped content, so the right and bottom edges including the
        // rounded bottom-right corner are always painted.
        Assert.Equal(434, root.Width);
        f.Window.KeyPressQwerty(Avalonia.Input.PhysicalKey.Escape, Avalonia.Input.RawInputModifiers.None); f.Pump();
        Assert.Equal(new Thickness(14, 0, 4, 4), f.Window.FindControl<Grid>("WindowLayout")!.Children.OfType<Border>().Last().Padding);
    }

    [AvaloniaFact]
    public void MenuHeaderCloseControlAddsOnlyASoftShadowOnHover()
    {
        using var f = new Fixture(); f.Pump();
        var titleButton = f.Window.FindControl<Button>("AppMenuButton")!;
        titleButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var panel = (Border?)typeof(MainWindow).GetField("appMenuPanel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(f.Window);
        Assert.NotNull(panel);
        var grid = Assert.IsType<Grid>(panel!.Child);
        var header = Assert.IsType<Grid>(grid.Children[0]);
        Assert.Equal(36, header.Height);
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var tabSurface = ((SolidColorBrush)light["TabSurface"]!).Color;
        Assert.Equal(tabSurface, ((SolidColorBrush)header.Background!).Color);
        var headerButton = Assert.IsType<Button>(header.Children[0]);
        Assert.Contains("appMenuClose", headerButton.Classes);
        Assert.Equal(32, headerButton.Bounds.Height);
        Assert.Equal(new Thickness(0), headerButton.BorderThickness);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)headerButton.Background!).Color);
        Assert.Single(headerButton.GetVisualDescendants().OfType<ShapePath>());
        Assert.Equal("Zamknij menu", Assert.Single(headerButton.GetVisualDescendants().OfType<TextBlock>()).Text);
        var presenter = headerButton.GetVisualDescendants().OfType<ContentPresenter>().First();
        var centre = headerButton.TranslatePoint(new Point(headerButton.Bounds.Width / 2, headerButton.Bounds.Height / 2), f.Window)!.Value;
        f.Window.MouseMove(centre); f.Pump();
        Assert.True(headerButton.IsPointerOver);
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        Assert.NotNull(headerButton.GetVisualDescendants().OfType<ShapePath>().Single().Effect);
        Assert.NotNull(headerButton.GetVisualDescendants().OfType<TextBlock>().Single().Effect);
        f.Window.MouseMove(new Point(300, 300)); f.Pump();
        Assert.Null(headerButton.GetVisualDescendants().OfType<ShapePath>().Single().Effect);
        Assert.Null(headerButton.GetVisualDescendants().OfType<TextBlock>().Single().Effect);
        headerButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Null(OpenMenuOf(f.Window));
        titleButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.NotNull(OpenMenuOf(f.Window));
        OpenMenuOf(f.Window)!.Close(); f.Pump();
    }

    [AvaloniaFact] public void OpenMenuLeftEdgeSitsOnTheApplicationButtonLeftEdge()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        var popup = OpenMenuOf(f.Window);
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(popup);
        Assert.NotNull(menu);
        Assert.Equal(-button.TranslatePoint(default, f.Window)!.Value.X, popup!.HorizontalOffset, 1);
        // The menu card starts on the window's left edge, regardless of the brand button's inset.
        Assert.InRange(Math.Abs(menu!.PointToScreen(default).X - f.Window.PointToScreen(default).X), 0, 1);
        popup.Close();
        f.Pump();
    }

    private static Popup? OpenMenuOf(MainWindow window) => (Popup?)typeof(MainWindow)
        .GetField("appMenuPopup", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
        ?.GetValue(window);

    private static ContextMenu? OpenMenuPanelOf(MainWindow window) => (ContextMenu?)typeof(MainWindow)
        .GetField("appMenu", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
        ?.GetValue(window);

    [AvaloniaFact] public void ApplicationButtonClosesItsOwnMenu()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        var popup = OpenMenuOf(f.Window);
        Assert.NotNull(popup);
        Assert.True(popup!.IsOpen);
        // Second press on the same button closes the menu without touching anything outside it.
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        Assert.False(popup.IsOpen);
        Assert.Null(OpenMenuOf(f.Window));
    }

    [AvaloniaFact] public void PressAfterLightDismissDoesNotReopenTheMenu()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        var popup = OpenMenuOf(f.Window);
        Assert.NotNull(popup);
        // A press outside the popup dismisses it first; the button's Click arrives right afterwards.
        popup!.Close();
        f.Pump();
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        f.Pump();
        Assert.Null(OpenMenuOf(f.Window));
        Assert.False(popup.IsOpen);
    }

    [AvaloniaFact] public void ThemeSettingsOfferExplicitApplyAndOptionalRestart()
    {
        using var f = new Fixture();
        UiMenu.Invoke(f.Window, "Ustawienia…");
        var dialog = Assert.Single(f.Window.OwnedWindows);
        var apply = dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Name == "ApplyThemeButton");
        var restart = dialog.GetVisualDescendants().OfType<CheckBox>().Single(b => b.Name == "RestartThemeChoice");
        Assert.Equal("Zastosuj motyw", apply.Content as string);
        Assert.False(restart.IsChecked);
        Assert.Contains("ponownie", Avalonia.Automation.AutomationProperties.GetName(restart)!, StringComparison.OrdinalIgnoreCase);
        dialog.Close();
    }

    [AvaloniaFact] public void ToolbarIconModeSettingPersistsInNewShell()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Window.Width = 1280; f.Pump();
        UiMenu.Invoke(f.Window, "Ustawienia…");
        var dialog = Assert.Single(f.Window.OwnedWindows);
        dialog.UpdateLayout(); Dispatcher.UIThread.RunJobs(); dialog.UpdateLayout();
        var combo = dialog.GetVisualDescendants().OfType<ComboBox>().Single(c => c.Name == "ToolbarIconModeChoice");
        Assert.Equal(2, combo.ItemCount);
        Assert.Equal(0, combo.SelectedIndex);
        combo.SelectedIndex = 1; f.Pump();
        Assert.True(f.Store.Load().ToolbarIconsOnly);
        dialog.Close(); f.Pump();
        Assert.Contains("icons-only", f.Window.Classes);
    }

    [AvaloniaFact] public void SelectedTabMergesWithTheToolBarAndKeepsRoundedJoin()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var item = list.GetRealizedContainers().OfType<ListBoxItem>().Single();
        Assert.Equal(new CornerRadius(0), item.CornerRadius);
        Assert.Equal(36, item.Bounds.Height);
        Assert.Equal(0, item.Margin.Right);
        Assert.Equal(0, item.TranslatePoint(default, list)!.Value.X);
        var presenter = item.GetVisualDescendants().OfType<ContentPresenter>().First(c => c.Name == "PART_ContentPresenter" && c.Bounds.Width > 50);
        var accent = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["AccentInk"]!).Color;
        Assert.Equal(new Thickness(0, 0, 0, 3), presenter.BorderThickness);
        Assert.Equal(accent, ((SolidColorBrush)presenter.BorderBrush!).Color);
        var tabSurface = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["TabSurface"]!).Color;
        Assert.Equal(tabSurface, ((SolidColorBrush)presenter.Background!).Color);
        Assert.Equal(tabSurface, ((SolidColorBrush)f.Left.Editor.Background!).Color);
    }

    [AvaloniaFact] public void SelectedTabSurfaceMatchesActiveWorkspaceContent()
    {
        foreach (var dark in new[] { false, true })
        {
            using var f = new Fixture(new() { Theme = dark ? AppTheme.Dark : AppTheme.Light });
            f.Pump();
            var variant = dark ? ThemeVariant.Dark : ThemeVariant.Light;
            var resources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[variant]!;
            var tabSurface = ((SolidColorBrush)resources["TabSurface"]!).Color;
            Assert.Equal(tabSurface, ((SolidColorBrush)resources["TitleSurface"]!).Color);
            Assert.Equal(tabSurface, ((SolidColorBrush)resources["HomeSurface"]!).Color);
            Assert.True(resources.ContainsKey("StripSurface"));
            f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
            var doc = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>().Single(i => i.IsSelected);
            var docPresenter = doc.GetVisualDescendants().OfType<ContentPresenter>().First(c => c.Name == "PART_ContentPresenter" && c.Bounds.Width > 50);
            Assert.Equal(tabSurface, ((ISolidColorBrush)docPresenter.Background!).Color);
            Assert.Equal(tabSurface, ((ISolidColorBrush)f.Left.Editor.Background!).Color);
        }
    }

    [AvaloniaFact]
    public void BarGlyphsHaveConsistentOpticalMarginsAndSaveAsStaysInSlot()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Window.Width = 1280; f.Pump();

        var topButtons = f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("topbar") && b.IsEffectivelyVisible).ToArray();
        var topBar = Assert.IsType<Border>(f.Window.FindControl<Grid>("WindowLayout")!.Children[0]);
        foreach (var button in topButtons)
        {
            var icon = button.GetVisualDescendants().OfType<ShapePath>().OrderByDescending(p => p.Width).First();
            var expected = button.Name is "TopUndoButton" or "TopRedoButton" ? 11.2 : 14.0;
            Assert.Equal(expected, icon.Width, 1);
            var glyph = VisualGlyphBounds(icon, topBar);
            Assert.InRange(Math.Abs(glyph.Y - (topBar.Bounds.Height - glyph.Bottom)), 0, 1.25);
            var centre = VisualGlyphCentre(icon, button);
            Assert.InRange(Math.Abs(centre.Y - button.Bounds.Height / 2), 0, 1.5);
            Assert.InRange(Math.Abs(centre.X - button.Bounds.Width / 2), 0, 1.5);
        }

        var tabButtons = f.Window.GetVisualDescendants().OfType<Button>().Where(b => b.Classes.Contains("tabbar") && b.IsEffectivelyVisible).ToArray();
        Assert.Equal(4, tabButtons.Length);
        foreach (var button in tabButtons)
        {
            var icon = button.GetVisualDescendants().OfType<ShapePath>().First(p => p.Width >= 14);
            Assert.InRange(icon.Bounds.Width, 13.5, 14.5);
            Assert.InRange(icon.Bounds.Height, 13.5, 14.5);
            var top = icon.TranslatePoint(default, f.Window)!.Value.Y;
            var bottom = top + icon.Bounds.Height;
            Assert.InRange(Math.Abs((top - 36) - (72 - bottom)), 0, 1);
            Assert.InRange(top - 36, 10.5, 11.5);
        }

        var item = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>().Single();
        var tabIcon = item.GetVisualDescendants().OfType<ShapePath>().First(p => p.Width >= 14);
        Assert.InRange(tabIcon.Bounds.Width, 13.5, 14.5);
        Assert.InRange(tabIcon.Bounds.Height, 13.5, 14.5);
        var iconTop = tabIcon.TranslatePoint(default, item)!.Value.Y;
        Assert.True(Math.Abs(iconTop - (item.Bounds.Height - iconTop - tabIcon.Bounds.Height)) <= 1, $"item={item.Bounds} icon={tabIcon.Bounds} top={iconTop}");

        var save = f.Window.FindControl<Button>("TopSaveButton")!;
        var saveAs = f.Window.FindControl<Button>("TopSaveAsButton")!;
        var savePath = Assert.IsType<ShapePath>(save.Content);
        var grid = Assert.IsType<Grid>(saveAs.Content);
        var saveAsPath = grid.Children.OfType<ShapePath>().First();
        Assert.Equal(savePath.Data!.Bounds, saveAsPath.Data!.Bounds);
        Assert.Equal(new Thickness(0), Assert.IsType<Border>(grid.Children.OfType<Border>().Single()).Margin);
        var badge = grid.Children.OfType<Border>().Single();
        var badgeOrigin = badge.TranslatePoint(default, grid)!.Value;
        Assert.True(badgeOrigin.X >= -0.1 && badgeOrigin.Y >= -0.1);
        Assert.True(badgeOrigin.X + badge.Bounds.Width <= 14.1 && badgeOrigin.Y + badge.Bounds.Height <= 14.1);

        var compareItem = f.Window.BuildEditorMenu().Items.OfType<MenuItem>().Single(i => i.Header as string == "Porównaj dwa dokumenty…");
        var compareMenuIcon = Assert.IsType<ShapePath>(compareItem.Icon);
        Assert.Equal(14, compareMenuIcon.Width);
        Assert.Equal(14, compareMenuIcon.Height);
        f.Window.CompareDocuments(f.Buffer("left.txt", "a"), f.Buffer("right.txt", "b")); f.Pump();
        var comparisonButtons = f.Window.FindControl<Border>("ComparisonBar")!.GetVisualDescendants().OfType<Button>().ToArray();
        Assert.Equal(3, comparisonButtons.Length);
        foreach (var button in comparisonButtons)
        {
            var glyph = Assert.Single(button.GetVisualDescendants().OfType<ShapePath>());
            Assert.InRange(glyph.Bounds.Width, 13.5, 14.5);
            Assert.InRange(glyph.Bounds.Height, 13.5, 14.5);
        }
    }

    [AvaloniaFact] public void TabsSitNextToEachOtherWithoutAGap()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(f.Buffer("one.txt", "one"));
        f.VM.OpenDocument(f.Buffer("two.txt", "two"));
        f.Pump();
        var items = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>()
            .OrderBy(item => item.TranslatePoint(default, f.Window)!.Value.X).ToArray();
        Assert.Equal(2, items.Length);
        var firstRight = items[0].TranslatePoint(new Point(items[0].Bounds.Width, 0), f.Window)!.Value.X;
        var secondLeft = items[1].TranslatePoint(default, f.Window)!.Value.X;
        // Tabs have no horizontal margin; the 3 DIP inset lives on the list itself, so every tab after
        // the first touches its neighbour and a hovered fill leaves no title-bar strip.
        Assert.Equal(0, secondLeft - firstRight, 1);
    }

    [AvaloniaFact] public void TabsHaveAUniformFixedWidthAndTrimLongTitles()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(new DocumentBuffer()); f.Pump();
        var shortTitle = f.VM.SelectedWorkspace!.Title;
        var longTitle = "Agents Standard Development Workflow Notes.md";
        f.VM.OpenDocument(f.Buffer(longTitle, "x")); f.Pump();
        var longDisplay = f.VM.SelectedWorkspace!.Title;
        Assert.NotEqual(shortTitle, longDisplay);
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var items = list.GetRealizedContainers().OfType<ListBoxItem>().ToArray();
        Assert.Equal(2, items.Length);
        Assert.All(items, item => Assert.Equal(180, item.Bounds.Width));
        var shortBlock = items.SelectMany(i => i.GetVisualDescendants().OfType<TextBlock>()).First(t => t.Text == shortTitle);
        var longBlock = items.SelectMany(i => i.GetVisualDescendants().OfType<TextBlock>()).First(t => t.Text == longDisplay);
        Assert.Equal(shortBlock.Bounds.Width, longBlock.Bounds.Width, 1);
        Assert.Equal(TextTrimming.CharacterEllipsis, longBlock.TextTrimming);
        Assert.Equal(longDisplay, ToolTip.GetTip(longBlock) as string);
        foreach (var item in items)
        {
            var close = item.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("tabX"));
            var rightInset = item.Bounds.Width - close.TranslatePoint(default, item)!.Value.X - close.Bounds.Width;
            Assert.Equal(4, rightInset, 1);
        }
    }

    [AvaloniaFact] public void SelectingAnOverflowingTabScrollsTheStripIntoView()
    {
        using var f = new Fixture(); f.Window.Width = 900; f.Pump();
        for (var i = 0; i < 6; i++) f.VM.OpenDocument(f.Buffer($"Dokument-{i}.txt", "x"));
        f.Pump();
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var scroll = list.GetVisualDescendants().OfType<ScrollViewer>().First();
        Assert.True(scroll.Extent.Width > scroll.Viewport.Width);
        // Opening the sixth tab already brings it into view.
        Assert.True(scroll.Offset.X > 0);
        var selected = list.GetRealizedContainers().OfType<ListBoxItem>().Single(i => i.IsSelected);
        var left = selected.TranslatePoint(default, scroll)!.Value.X;
        Assert.True(left >= -0.5 && left + selected.Bounds.Width <= scroll.Viewport.Width + 0.5);
        // Selecting the first tab scrolls the strip back to its start, and the last tab back to the right.
        f.VM.SelectedWorkspace = f.VM.Workspaces.First(); f.Pump();
        Assert.InRange(scroll.Offset.X, 0, 4);
        f.VM.SelectedWorkspace = f.VM.Workspaces.Last(); f.Pump();
        Assert.True(scroll.Offset.X > 0);
        selected = list.GetRealizedContainers().OfType<ListBoxItem>().Single(i => i.IsSelected);
        left = selected.TranslatePoint(default, scroll)!.Value.X;
        Assert.True(left >= -0.5 && left + selected.Bounds.Width <= scroll.Viewport.Width + 0.5);
    }

    [AvaloniaFact] public void TabCloseGlyphHasEqualInsetsAndGrowsInsteadOfShowingABox()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var item = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>().Single();
        var close = item.GetVisualDescendants().OfType<Button>().Single(button => button.Classes.Contains("tabX"));
        var glyph = close.GetVisualDescendants().OfType<ShapePath>().Single();
        Assert.Equal(25, close.Bounds.Width);
        Assert.Equal(25, close.Bounds.Height);
        var topLeft = close.TranslatePoint(default, item)!.Value;
        Assert.True(Math.Abs(topLeft.Y + close.Bounds.Height / 2 - item.Bounds.Height / 2) <= 1, $"item={item.Bounds} close={close.Bounds} topLeft={topLeft}");
        Assert.True(Math.Abs(topLeft.Y - (item.Bounds.Height - topLeft.Y - close.Bounds.Height)) <= 1, $"item={item.Bounds} close={close.Bounds} topLeft={topLeft}");
        Assert.Equal(4, item.Bounds.Width - topLeft.X - close.Bounds.Width, 1);
        Assert.Equal(1.3, glyph.StrokeThickness);
        var presenter = close.GetVisualDescendants().OfType<ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");
        ((Avalonia.Controls.IPseudoClasses)close.Classes).Set(":pointerover", true); f.Pump();
        // The hover is the glyph: 12% larger, a heavier stroke, and no background box at all.
        Assert.Equal(Colors.Transparent, ((ISolidColorBrush)presenter.Background!).Color);
        Assert.Equal(1.5, glyph.StrokeThickness);
        var scale = Assert.IsType<TransformOperations>(glyph.RenderTransform);
        Assert.Equal(1.12, scale.Value.M11, 2);
        Assert.Equal(1.12, scale.Value.M22, 2);
        ((Avalonia.Controls.IPseudoClasses)close.Classes).Set(":pointerover", false); f.Pump();
    }

    [AvaloniaFact] public void WindowControlsFillTheTitleBarAndCentreTheirGlyphs()
    {
        using var f = new Fixture(); f.Pump();
        var captions = f.Window.GetVisualDescendants().OfType<Button>().Where(button => button.Classes.Contains("caption")).ToArray();
        Assert.Equal(3, captions.Length);
        foreach (var caption in captions)
        {
            Assert.Equal(36, caption.Bounds.Height);
            Assert.Equal(0, caption.TranslatePoint(default, f.Window)!.Value.Y);
            Assert.Equal(new CornerRadius(0), caption.CornerRadius);
            var glyph = caption.GetVisualDescendants().OfType<ShapePath>().Single();
            Assert.InRange(glyph.Bounds.Width, 13.5, 14.5);
            Assert.InRange(glyph.Bounds.Height, 13.5, 14.5);
            var centre = VisualGlyphCentre(glyph, caption);
            Assert.Equal(22, centre.X, 1);
            Assert.Equal(18, centre.Y, 1);
        }
        var close = captions.Single(button => button.Classes.Contains("close"));
        var right = close.TranslatePoint(new Point(close.Bounds.Width, 0), f.Window)!.Value.X;
        Assert.Equal(f.Window.Bounds.Width, right, 1);
        var presenter = close.GetVisualDescendants().OfType<ContentPresenter>().First(p => p.Name == "PART_ContentPresenter");
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        ((Avalonia.Controls.IPseudoClasses)close.Classes).Set(":pointerover", true); f.Pump();
        Assert.Equal(((SolidColorBrush)light["CaptionCloseHover"]!).Color, ((ISolidColorBrush)presenter.Background!).Color);
        Assert.Equal(new CornerRadius(0), presenter.CornerRadius);
        ((Avalonia.Controls.IPseudoClasses)close.Classes).Set(":pointerover", false); f.Pump();
    }

    [AvaloniaFact] public void ApplicationMenuKeepsItsWidthWhenTheLongestItemIsHovered()
    {
        using var f = new Fixture(); f.Pump();
        f.Window.FindControl<Button>("AppMenuButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(menu);
        var width = menu!.Bounds.Width;
        // 434 DIP is 5% above the 413 DIP natural width measured in the render harness.
        Assert.Equal(434, width);
        var widest = menu.Items.OfType<MenuItem>().OrderByDescending(item => (item.Header as string)?.Length ?? 0).First();
        Assert.Contains("Synchronizacja", widest.Header as string);
        Assert.True(widest.Bounds.Width <= width - 8);
        ((Avalonia.Controls.IPseudoClasses)widest.Classes).Set(":pointerover", true); f.Pump();
        // Hovering that item must not resize or shift the open panel.
        Assert.Equal(width, menu.Bounds.Width);
        Assert.Equal(width, menu.Width);
        ((Avalonia.Controls.IPseudoClasses)widest.Classes).Set(":pointerover", false); f.Pump();
        OpenMenuOf(f.Window)!.Close(); f.Pump();
    }

    [AvaloniaFact] public void WindowsAreOpaqueWithoutAcrylic()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.txt", "left")); f.Pump();
        Assert.DoesNotContain(WindowTransparencyLevel.AcrylicBlur, f.Window.TransparencyLevelHint);
        Assert.DoesNotContain(f.Window.GetVisualDescendants(), control => control is ExperimentalAcrylicBorder);
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        ThemeCatalog.Apply(f.Window, AppPalette.Default);
        Assert.Equal(255, ((SolidColorBrush)light["TitleSurface"]!).Color.A);
        Assert.Equal(255, ((SolidColorBrush)light["HomeSurface"]!).Color.A);
        Assert.Equal(((SolidColorBrush)light["TabSurface"]!).Color, ((SolidColorBrush)light["TitleSurface"]!).Color);
        f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.IsType<NoteixDialog>(Assert.Single(f.Window.OwnedWindows));
        Assert.DoesNotContain(WindowTransparencyLevel.AcrylicBlur, dialog.TransparencyLevelHint);
        Assert.DoesNotContain(dialog.GetVisualDescendants(), control => control is ExperimentalAcrylicBorder);
        dialog.Close();
    }

    [AvaloniaFact] public void TitleBarUsesTheToolbarSurfaceWithoutAcrylic()
    {
        using var f = new Fixture(); f.Pump();
        var layout = f.Window.FindControl<Grid>("WindowLayout")!;
        var title = Assert.IsType<Border>(layout.Children[0]);
        var light = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        Assert.Equal(((SolidColorBrush)light["TabSurface"]!).Color, ((SolidColorBrush)title.Background!).Color);
        Assert.DoesNotContain(f.Window.GetVisualDescendants(), control => control is ExperimentalAcrylicBorder);
        Assert.Equal(36, layout.RowDefinitions[0].Height.Value);
        Assert.Equal(255, ((SolidColorBrush)light["HomeSurface"]!).Color.A);
        UiMenu.Invoke(f.Window, "Ustawienia…");
        var dialog = Assert.Single(f.Window.OwnedWindows);
        var dialogTitle = dialog.GetVisualDescendants().OfType<Border>().FirstOrDefault(b => b.Background is SolidColorBrush brush && brush.Color == ((SolidColorBrush)light["TabSurface"]!).Color);
        Assert.NotNull(dialogTitle);
        dialog.Close();
    }

    [AvaloniaFact] public void DarkOceanPaletteIsMutedAndKeepsTheTitleBarDark()
    {
        using var f = new Fixture(new() { Theme = AppTheme.Dark, Palette = AppPalette.Ocean });
        f.VM.OpenDocument(f.Buffer("ocean.cs", "class Ocean {}")); f.Pump();
        var resources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Dark]!;
        var accent = ((SolidColorBrush)resources["AccentInk"]!).Color;
        var ink = ((SolidColorBrush)resources["Ink"]!).Color;
        var title = ((SolidColorBrush)resources["TitleSurface"]!).Color;
        var home = ((SolidColorBrush)resources["HomeSurface"]!).Color;
        Assert.True(accent.R < 100 && accent.G < 160 && accent.B < 170);
        Assert.True(ink.R < 210 && ink.G < 220 && ink.B < 225);
        Assert.True(title.R < 20 && title.G < 45 && title.B < 55);
        Assert.Equal(255, home.A);
        Assert.Equal(255, title.A);
        Assert.Equal(((SolidColorBrush)resources["TabSurface"]!).Color, title);
        Assert.Equal(ThemeName.DarkPlus, ThemeCatalog.Syntax(AppPalette.Ocean, dark: true));
        Assert.Equal(((SolidColorBrush)resources["TabSurface"]!).Color,
            ((SolidColorBrush)f.Left.Editor.Background!).Color);
        Assert.Equal(((SolidColorBrush)resources["Ink"]!).Color,
            ((SolidColorBrush)f.Left.Editor.Foreground!).Color);
    }

    [AvaloniaTheory][InlineData(AppPalette.Default)][InlineData(AppPalette.Graphite)][InlineData(AppPalette.Ocean)][InlineData(AppPalette.Plum)][InlineData(AppPalette.Sand)]
    public void IconsAndSelectionTakeTheirToneFromThePalette(AppPalette palette)
    {
        using var f = new Fixture(); f.Pump();
        foreach (var variant in new[] { ThemeVariant.Light, ThemeVariant.Dark })
        {
            ThemeCatalog.Apply(f.Window, palette);
            var resources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[variant]!;
            var icon = ((SolidColorBrush)resources["IconInk"]!).Color;
            var muted = ((SolidColorBrush)resources["MutedInk"]!).Color;
            var accent = ((SolidColorBrush)resources["AccentInk"]!).Color;
            var selection = ((SolidColorBrush)resources["SelectionSurface"]!).Color;
            var card = ((SolidColorBrush)resources["CardSurface"]!).Color;
            Assert.NotEqual(muted, icon);
            Assert.NotEqual(accent, icon);
            Assert.NotEqual(card, selection);
            Assert.Equal(255, selection.A);
        }
    }

    [AvaloniaFact] public void FolderTreeUsesVectorFileTypeIcons()
    {
        var registry = new DocumentRegistry();
        FolderNode Node(string name) => new("/tmp", new FolderEntry("/tmp/" + name, name, false), registry);
        var html = Node("index.html"); var css = Node("style.css"); var code = Node("Program.cs"); var folder = new FolderNode("/tmp", new FolderEntry("/tmp/assets", "assets", true), registry);
        Assert.NotNull(html.IconGeometry); Assert.NotNull(code.IconGeometry);
        Assert.Equal(3, new[] { html.IconBrush, css.IconBrush, code.IconBrush }.Distinct().Count());
        Assert.NotEqual(html.IconBrush, folder.IconBrush);
        Assert.All(new[] { html, css, code, folder }, node => Assert.NotNull(node.IconBrush));
    }

    [AvaloniaFact] public void PrimaryAndActiveTabStatesUseTheAccent()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var resources = (ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!;
        var accent = ((SolidColorBrush)resources["AccentInk"]!).Color;
        var title = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>().Single()
            .GetVisualDescendants().OfType<TextBlock>().Single(t => t.Classes.Contains("tabTitle"));
        Assert.Equal(((SolidColorBrush)resources["Ink"]!).Color, ((SolidColorBrush)title.Foreground!).Color);
        f.Window.FindControl<Button>("CompareFilesButton")!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var dialog = Assert.Single(f.Window.OwnedWindows);
        var compare = dialog.GetVisualDescendants().OfType<Button>().Single(b => b.Classes.Contains("primary"));
        Assert.Equal("Porównaj", compare.Content as string);
        Assert.Equal(accent, ((SolidColorBrush)compare.Background!).Color);
        dialog.Close();
    }

    [AvaloniaFact] public void ApplicationButtonReplacesTheHamburgerAndOpensTheMenu()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Window.Width = 1280; f.Pump();
        var app = f.Window.FindControl<Button>("AppMenuButton")!;
        Assert.Equal("Noteix", ToolTip.GetTip(app) as string);
        Assert.Empty(app.GetVisualDescendants().OfType<TextBlock>());
        Assert.Single(app.GetVisualDescendants().OfType<Image>());
        Assert.DoesNotContain(f.Window.GetVisualDescendants().OfType<Button>(), b => Avalonia.Automation.AutomationProperties.GetName(b) == "Menu edytora");
        app.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        Assert.NotNull(popup);
        Assert.Equal(PlacementMode.BottomEdgeAlignedLeft, popup!.Placement);
        popup.Close(); f.Pump();
    }

    [AvaloniaFact] public void ApplicationMenuIsRenderedInsideTheWindowInsteadOfASeparateWindow()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(popup);
        Assert.NotNull(menu);
        // This is the guarantee against DPI drift: no separate Win32 popup window is created at all,
        // so the menu is laid out in the window's own DIP coordinate space.
        Assert.True(popup!.ShouldUseOverlayLayer);
        Assert.True(popup.IsUsingOverlayLayer);
        Assert.IsType<OverlayPopupHost>(popup.Host);
        Assert.Same(f.Window, TopLevel.GetTopLevel(menu));
        Assert.Equal(new Point(0, 36), menu!.TranslatePoint(default, f.Window));
        var panel = (Border?)typeof(MainWindow).GetField("appMenuPanel", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.GetValue(f.Window);
        Assert.NotNull(panel);
        Assert.Equal(new Point(0, 0), panel!.TranslatePoint(default, f.Window));
        // Keyboard navigation lives on the panel, so it has to own the focus while the menu is open.
        Assert.True(menu.IsFocused);
        popup.Close(); f.Pump();
    }

    [AvaloniaFact] public void ApplicationMenuClosesAfterChoosingAnItem()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(popup);
        var item = menu!.Items.OfType<MenuItem>().Single(i => i.Header as string == "Pokaż/ukryj pliki projektu");
        item.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        f.Pump();
        Assert.False(popup!.IsOpen);
        Assert.Null(OpenMenuOf(f.Window));
        foreach (var dialog in f.Window.OwnedWindows.ToArray()) dialog.Close();
    }

    [AvaloniaFact] public void EscapeClosesTheApplicationMenu()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(popup);
        menu!.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Escape });
        f.Pump();
        Assert.False(popup!.IsOpen);
        Assert.Null(OpenMenuOf(f.Window));
    }

    [AvaloniaFact] public void ApplicationMenuHeightIsCappedToTheWindow()
    {
        using var f = new Fixture(); f.Window.Height = 360; f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        Assert.NotNull(popup);
        // The overlay menu cannot spill outside the window, so a short window gets a scrolling menu.
        Assert.Equal(Math.Max(140, f.Window.Bounds.Height), popup!.MaxHeight);
        Assert.Equal(Math.Max(100, f.Window.Bounds.Height - 36), OpenMenuPanelOf(f.Window)!.MaxHeight);
        // The cap follows the window while the menu stays open.
        f.Window.Height = 500; f.Pump();
        Assert.Equal(500, popup.MaxHeight);
        Assert.Equal(464, OpenMenuPanelOf(f.Window)!.MaxHeight);
        popup.Close(); f.Pump();
    }

    [AvaloniaFact] public void PressingOutsideTheOverlayMenuDismissesIt()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var popup = OpenMenuOf(f.Window);
        Assert.NotNull(popup);
        // The window's light-dismiss layer sits above the content but below the overlay popup.
        f.Window.MouseDown(new Point(600, 500), MouseButton.Left);
        f.Window.MouseUp(new Point(600, 500), MouseButton.Left);
        f.Pump();
        Assert.False(popup!.IsOpen);
        Assert.Null(OpenMenuOf(f.Window));
    }

    [AvaloniaFact] public void ArrowKeysMoveThroughTheOverlayMenu()
    {
        using var f = new Fixture(); f.Pump();
        var button = f.Window.FindControl<Button>("AppMenuButton")!;
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        var menu = OpenMenuPanelOf(f.Window);
        Assert.NotNull(menu);
        menu!.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Down });
        f.Pump();
        Assert.Equal(1, menu.SelectedIndex);
        menu.RaiseEvent(new KeyEventArgs { RoutedEvent = InputElement.KeyDownEvent, Key = Key.Down });
        f.Pump();
        Assert.Equal(2, menu.SelectedIndex);
        OpenMenuOf(f.Window)!.Close(); f.Pump();
    }

    [AvaloniaFact] public void ApplicationButtonTogglesItsMenu()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var app = f.Window.FindControl<Button>("AppMenuButton")!;
        var presenter = app.GetVisualDescendants().OfType<ContentPresenter>().First();
        app.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.Contains("open", app.Classes);
        var card = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["CardSurface"]!).Color;
        // While open the fill lives on the templated presenter; the button itself stays transparent.
        Assert.Equal(card, ((ISolidColorBrush)presenter.Background!).Color);
        var ink = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["Ink"]!).Color;
        Assert.Equal(ink, ((SolidColorBrush)app.Foreground!).Color);
        var menuSurface = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["TabSurface"]!).Color;
        Assert.Equal(menuSurface, ((SolidColorBrush)f.Window.BuildEditorMenu().Background!).Color);
        app.RaiseEvent(new RoutedEventArgs(Button.ClickEvent)); f.Pump();
        Assert.DoesNotContain("open", app.Classes);
    }

    [AvaloniaFact] public void MiddleClickClosesTheClickedWorkspace()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(f.Buffer("one.txt", "one"));
        f.VM.OpenDocument(f.Buffer("two.txt", "two"));
        f.Pump();
        var list = f.Window.FindControl<ListBox>("WorkspaceList")!;
        var second = list.GetRealizedContainers().OfType<ListBoxItem>()
            .Single(item => ((HomeWorkspaceViewModel)item.DataContext!).Buffer?.Title == "two.txt");
        var point = second.TranslatePoint(new Point(second.Bounds.Width / 2, second.Bounds.Height / 2), f.Window)!.Value;
        f.Window.MouseDown(point, MouseButton.Middle);
        f.Window.MouseUp(point, MouseButton.Middle);
        f.Pump();
        Assert.Single(f.VM.Workspaces);
        Assert.Equal("one.txt", f.VM.SelectedWorkspace!.Buffer!.Title);
    }

    [AvaloniaFact] public async Task ClosingTheLastTabClosesTheApplication()
    {
        using var f = new Fixture();
        await f.Window.StartupWork;
        f.Pump();
        var close = f.Window.FindControl<ListBox>("WorkspaceList")!.GetRealizedContainers().OfType<ListBoxItem>().Single()
            .GetVisualDescendants().OfType<Button>().Single(button => button.Classes.Contains("tabClose"));
        close.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Task.Delay(30);
        f.Pump();
        Assert.False(f.Window.IsVisible);
    }

    [AvaloniaFact] public void StatusBarRowStaysOpaque()
    {
        using var f = new Fixture(); f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var row = f.Window.FindControl<Grid>("WindowLayout")!.Children.OfType<Border>().Last();
        var expected = ((SolidColorBrush)((ResourceDictionary)f.Window.Resources.ThemeDictionaries[ThemeVariant.Light]!)["TabSurface"]!).Color;
        Assert.Equal(expected, ((SolidColorBrush)row.Background!).Color);
    }

    [AvaloniaFact] public async Task ProjectSearchPanelFindsTextInFolder()
    {
        using var f = new Fixture();
        Directory.CreateDirectory(Path.Combine(f.Root, "sub"));
        await File.WriteAllTextAsync(Path.Combine(f.Root, "a.cs"), "class Alpha {}\n");
        await File.WriteAllTextAsync(Path.Combine(f.Root, "sub", "b.txt"), "Alpha text\n");
        await f.Window.OpenFolderPathAsync(f.Root); f.Pump();
        f.Window.OpenProjectSearch(); f.Pump();
        Assert.True(f.Window.FindControl<Border>("ProjectSearchPanel")!.IsVisible);
        f.Window.FindControl<TextBox>("ProjectSearchQuery")!.Text = "Alpha";
        await f.Window.RunProjectSearchAsync(); f.Pump();
        Assert.Equal(2, f.Window.FindControl<ListBox>("ProjectSearchResults")!.ItemCount);
        Assert.Contains("Wyniki: 2", f.Window.FindControl<TextBlock>("ProjectSearchStatus")!.Text);
    }

    [AvaloniaFact] public void HorizontalSplitArrangesPanesInRows()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(f.Buffer("a.cs", "class A {}")); f.Pump();
        var workspace = f.VM.SelectedWorkspace!;
        workspace.Split(); f.Pump();
        var layout = f.Window.FindControl<Grid>("SplitLayout")!;
        Assert.Equal(3, layout.ColumnDefinitions.Count);
        Assert.Empty(layout.RowDefinitions);
        workspace.SplitOrientation = SplitOrientation.Horizontal; f.Pump();
        Assert.Empty(layout.ColumnDefinitions);
        Assert.Equal(3, layout.RowDefinitions.Count);
        Assert.Equal(0, Grid.GetRow(f.Window.FindControl<Grid>("LeftHost")!));
        Assert.Equal(2, Grid.GetRow(f.Window.FindControl<Grid>("RightHost")!));
        Assert.Equal(GridResizeDirection.Rows, f.Window.FindControl<GridSplitter>("PanelSplitter")!.ResizeDirection);
    }

    [AvaloniaFact] public void EditorShortcutsDuplicateMoveAndCommentLines()
    {
        using var f = new Fixture();
        f.VM.OpenDocument(f.Buffer("a.cs", "class A {}\nclass B {}")); f.Pump();
        var pane = f.Window.FindControl<DocumentPane>("DocumentView")!;
        pane.Editor.TextArea.Focus(); pane.Editor.CaretOffset = 0; f.Pump();
        f.Window.KeyPressQwerty(PhysicalKey.Slash, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.Slash, RawInputModifiers.Control); f.Pump();
        Assert.StartsWith("// class A", pane.Buffer!.Document.Text);
        f.Window.KeyPressQwerty(PhysicalKey.Slash, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.Slash, RawInputModifiers.Control); f.Pump();
        Assert.StartsWith("class A", pane.Buffer!.Document.Text);
        f.Window.KeyPressQwerty(PhysicalKey.D, RawInputModifiers.Control | RawInputModifiers.Shift); f.Window.KeyReleaseQwerty(PhysicalKey.D, RawInputModifiers.Control | RawInputModifiers.Shift); f.Pump();
        Assert.Equal(3, pane.Buffer!.Document.LineCount);
        f.Window.KeyPressQwerty(PhysicalKey.ArrowDown, RawInputModifiers.Alt); f.Window.KeyReleaseQwerty(PhysicalKey.ArrowDown, RawInputModifiers.Alt); f.Pump();
        Assert.NotEqual("class A {}\nclass A {}\nclass B {}", pane.Buffer!.Document.Text);
        pane.Buffer!.Document.Text = "if (x) {"; pane.Editor.CaretOffset = 8; f.Pump();
        f.Window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None); f.Window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None); f.Pump();
        Assert.Equal("if (x) {\r\n    ", pane.Buffer!.Document.Text);
    }

    [AvaloniaFact] public async Task TrimOnSaveRemovesTrailingWhitespaceOnlyWhenEnabled()
    {
        using var f = new Fixture(new AppSettings { TrimTrailingWhitespaceOnSave = true });
        var path = Path.Combine(f.Root, "trim.txt");
        await File.WriteAllTextAsync(path, "a  \r\nb\t\r\n");
        await f.Window.OpenPathAsync(path); f.Pump();
        var pane = f.Window.FindControl<DocumentPane>("DocumentView")!;
        pane.Editor.Document.Replace(0, 0, "x"); f.Pump();
        f.Window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control); f.Window.KeyReleaseQwerty(PhysicalKey.S, RawInputModifiers.Control);
        for (var i = 0; i < 100 && pane.Buffer!.IsModified; i++) await Task.Delay(10);
        Assert.Equal("xa\r\nb\r\n", await File.ReadAllTextAsync(path));
        Assert.False(pane.Buffer!.IsModified);
    }

    [AvaloniaFact] public async Task SaveAllWritesEveryDirtyDocument()
    {
        using var f = new Fixture();
        var one = Path.Combine(f.Root, "one.txt"); var two = Path.Combine(f.Root, "two.txt");
        await File.WriteAllTextAsync(one, "one"); await File.WriteAllTextAsync(two, "two");
        await f.Window.OpenPathAsync(one); await f.Window.OpenPathAsync(two); f.Pump();
        foreach (var buffer in f.VM.AllBuffers) buffer.Document.Text += "!";
        f.Window.KeyPressQwerty(PhysicalKey.S, RawInputModifiers.Control | RawInputModifiers.Alt); f.Window.KeyReleaseQwerty(PhysicalKey.S, RawInputModifiers.Control | RawInputModifiers.Alt);
        for (var i = 0; i < 150 && f.VM.AllBuffers.Any(b => b.IsModified); i++) await Task.Delay(10);
        Assert.DoesNotContain(f.VM.AllBuffers, b => b.IsModified);
        Assert.Equal("one!", await File.ReadAllTextAsync(one));
        Assert.Equal("two!", await File.ReadAllTextAsync(two));
    }
}
