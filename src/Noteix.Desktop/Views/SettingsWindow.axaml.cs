using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
namespace Noteix.Desktop.Views;
public partial class SettingsWindow : Window
{
    public ContentControl Body => SettingsBody;
    public ExperimentalAcrylicBorder Acrylic => WindowAcrylic;
    public SettingsWindow()
    {
        InitializeComponent(); PropertyChanged += (_, e) => { if (e.Property == OffScreenMarginProperty) SettingsLayout.Margin = OffScreenMargin; };
    }
    private void CloseSettings(object? sender, RoutedEventArgs e) => Close();
    private void ToggleMaximize(object? sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void DragTitle(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        if (e.ClickCount == 2) ToggleMaximize(sender, e); else BeginMoveDrag(e); e.Handled = true;
    }
}
