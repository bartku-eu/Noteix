using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Styling;
namespace Noteix.Desktop.Views;
public partial class MainWindow : Window
{
 public MainWindow() => InitializeComponent();
 private void ToggleTheme(object? sender, RoutedEventArgs e)
 {
  if (Application.Current is {} app) app.RequestedThemeVariant = ActualThemeVariant == ThemeVariant.Dark ? ThemeVariant.Light : ThemeVariant.Dark;
 }
}
