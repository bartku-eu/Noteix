using System.Globalization;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Noteix.Desktop;
namespace Noteix.Desktop.Views;

/// <summary>Shared two-pane About card with a responsive compact layout below 560 DIP.</summary>
public partial class AboutPanel : UserControl
{
    public const double CompactBreakpoint = 560;
    private bool? compactLayout;
    public AboutPanel()
    {
        InitializeComponent();
        SizeChanged += (_, e) => UpdateLayoutMode(e.NewSize.Width);
        UpdateLayoutMode(720);
        ApplyCulture(CultureInfo.CurrentUICulture);
    }
    public void ApplyCulture(CultureInfo culture)
    {
        var strings = AboutLocalization.For(culture);
        AppDescription.Text = strings.Description;
        VersionLabel.Text = strings.VersionLabel;
        BuildLabel.Text = strings.BuildLabel;
        VersionValue.Text = BuildInfo.Phase;
        BuildValue.Text = BuildInfo.BuildId;
        CreatorLabel.Text = strings.CreatorLabel;
        WebsiteText.Text = strings.WebsiteLabel;
        GitHubText.Text = strings.GitHubLabel;
        FacebookText.Text = strings.FacebookLabel;
        XText.Text = strings.XLabel;
        FacebookStatus.Text = strings.SoonLabel;
        XStatus.Text = strings.SoonLabel;
        CopyrightText.Text = strings.Copyright;
        WebsiteLink.Tag = AboutLocalization.WebsiteUrl;
        GitHubLink.Tag = AboutLocalization.GitHubUrl;
        ToolTip.SetTip(WebsiteLink, $"{strings.OpenLinkPrefix} {AboutLocalization.WebsiteUrl}");
        ToolTip.SetTip(GitHubLink, $"{strings.OpenLinkPrefix} {AboutLocalization.GitHubUrl}");
        AutomationProperties.SetName(WebsiteLink, strings.WebsiteLabel);
        AutomationProperties.SetName(GitHubLink, strings.GitHubLabel);
        AutomationProperties.SetName(FacebookSlot, $"{strings.FacebookLabel}: {strings.SoonLabel}");
        AutomationProperties.SetName(XSlot, $"{strings.XLabel}: {strings.SoonLabel}");
    }
    private void UpdateLayoutMode(double width)
    {
        var compact = width > 0 && width < CompactBreakpoint;
        if (compactLayout == compact) return;
        compactLayout = compact;
        PaneGrid.ColumnDefinitions.Clear();
        PaneGrid.RowDefinitions.Clear();
        if (compact)
        {
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(1, GridUnitType.Star));
            PaneGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            PaneGrid.RowDefinitions.Add(new RowDefinition(new GridLength(1, GridUnitType.Pixel)));
            PaneGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Grid.SetColumn(AppPane, 0); Grid.SetRow(AppPane, 0);
            Grid.SetColumn(PaneSeparator, 0); Grid.SetRow(PaneSeparator, 1);
            Grid.SetColumn(CreatorPane, 0); Grid.SetRow(CreatorPane, 2);
            Grid.SetColumnSpan(PaneSeparator, 1);
            PaneSeparator.Width = double.NaN; PaneSeparator.Height = 1;
            PaneSeparator.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
            PaneSeparator.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
            AppPane.Padding = new Thickness(16);
            CreatorPane.Padding = new Thickness(16);
            AppHeader.Spacing = 12;
            AppLogo.Width = 48; AppLogo.Height = 48;
            AppName.FontSize = 22;
            AppDescription.Margin = new Thickness(0, 14, 0, 0);
            Card.MinHeight = 0;
        }
        else
        {
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1.55, GridUnitType.Star)));
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            PaneGrid.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1, GridUnitType.Star)));
            PaneGrid.RowDefinitions.Add(new RowDefinition(1, GridUnitType.Star));
            Grid.SetColumn(AppPane, 0); Grid.SetRow(AppPane, 0);
            Grid.SetColumn(PaneSeparator, 1); Grid.SetRow(PaneSeparator, 0);
            Grid.SetColumn(CreatorPane, 2); Grid.SetRow(CreatorPane, 0);
            PaneSeparator.Width = 1; PaneSeparator.Height = double.NaN;
            PaneSeparator.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center;
            PaneSeparator.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
            AppPane.Padding = new Thickness(24, 20);
            CreatorPane.Padding = new Thickness(24, 20);
            AppHeader.Spacing = 14;
            AppLogo.Width = 56; AppLogo.Height = 56;
            AppName.FontSize = 24;
            AppDescription.Margin = new Thickness(0, 18, 0, 0);
            Card.MinHeight = 380;
        }
    }
    private async void OpenLink(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: string url } || !Uri.TryCreate(url, UriKind.Absolute, out var uri)) return;
        if (TopLevel.GetTopLevel(this) is { } top) await top.Launcher.LaunchUriAsync(uri);
    }
}
