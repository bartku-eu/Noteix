using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;
public partial class MainWindow : Window
{
 private readonly SettingsStore settingsStore;
 private AppSettings settings;
 private static string Version => typeof(MainWindow).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion.Split('+')[0];
 public MainWindow() : this(new SettingsStore(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Noteix", "settings.json"))) { }
 public MainWindow(SettingsStore settingsStore)
 {
  this.settingsStore = settingsStore;
  InitializeComponent();
  settings = settingsStore.Load();
  ApplyTheme();
  Status.Text = $"Noteix {Version}";
  Opened += (_, _) => FitToScreen();
  AddHandler(KeyDownEvent, NavigateTabs, RoutingStrategies.Tunnel);
 }
 private void NavigateTabs(object? sender, KeyEventArgs e)
 {
  if (e.Key != Key.Tab || !e.KeyModifiers.HasFlag(KeyModifiers.Control) || DataContext is not MainWindowViewModel vm) return;
  var direction = e.KeyModifiers.HasFlag(KeyModifiers.Shift) ? -1 : 1;
  var index = vm.SelectedWorkspace is null ? 0 : vm.Workspaces.IndexOf(vm.SelectedWorkspace);
  vm.SelectedWorkspace = vm.Workspaces[(index + direction + vm.Workspaces.Count) % vm.Workspaces.Count];
  e.Handled = true;
 }
 private void FitToScreen()
 {
  var screen = Screens.ScreenFromWindow(this);
  if (screen is null) return;
  Width = Math.Min(Width, screen.WorkingArea.Width / screen.Scaling);
  Height = Math.Min(Height, screen.WorkingArea.Height / screen.Scaling);
 }
 private void ApplyTheme()
 {
  if (Application.Current is {} app) app.RequestedThemeVariant = settings.Theme switch { AppTheme.Light => ThemeVariant.Light, AppTheme.Dark => ThemeVariant.Dark, _ => ThemeVariant.Default };
 }
 private void Minimize(object? sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
 private void Maximize(object? sender, RoutedEventArgs e)
 {
  WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
 }
 private void CloseWindow(object? sender, RoutedEventArgs e) => Close();
 private void ShowPlannedFeature(object? sender, RoutedEventArgs e)
 {
  Status.Text = $"Ta funkcja będzie dostępna w etapie {(sender as Button)?.Tag}.";
 }
 private void CloseTab(object? sender, RoutedEventArgs e)
 {
  if (sender is Button { Tag: HomeWorkspaceViewModel workspace } && DataContext is MainWindowViewModel vm) vm.CloseWorkspaceCommand.Execute(workspace);
  e.Handled = true;
 }
 private void TitlePressed(object? sender, PointerPressedEventArgs e)
 {
  if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
  if (e.ClickCount == 2) Maximize(sender, e);
  else BeginMoveDrag(e);
  e.Handled = true;
 }
 private async void ShowSettings(object? sender, RoutedEventArgs e)
 {
  var dialog = CreateDialog("Ustawienia", 420, 300);
  var theme = new ComboBox { ItemsSource = new[] { "Systemowy", "Jasny", "Ciemny" }, SelectedIndex = (int)settings.Theme, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch };
  var error = new TextBlock { TextWrapping = Avalonia.Media.TextWrapping.Wrap, Foreground = Avalonia.Media.Brushes.IndianRed };
  theme.SelectionChanged += (_, _) =>
  {
   if (theme.SelectedIndex < 0) return;
   settings = settings with { Theme = (AppTheme)theme.SelectedIndex };
   ApplyTheme();
   try { settingsStore.Save(settings); error.Text = ""; }
   catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { error.Text = "Nie udało się zapisać ustawień. " + ex.Message; }
  };
  var close = new Button { Content = "Zamknij", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Right };
  close.Click += (_, _) => dialog.Close();
  dialog.Content = new StackPanel { Margin = new Thickness(24), Spacing = 16, Children = { new TextBlock { Text = "Wygląd", FontSize = 22, FontWeight = Avalonia.Media.FontWeight.SemiBold }, new TextBlock { Text = "Motyw aplikacji" }, theme, error, close } };
  await dialog.ShowDialog(this);
 }
 private async void ShowAbout(object? sender, RoutedEventArgs e)
 {
  var dialog = CreateDialog("O aplikacji", 400, 350);
  var close = new Button { Content = "Zamknij", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
  close.Click += (_, _) => dialog.Close();
  var repository = new Button { Content = "Repozytorium na GitHub", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center };
  repository.Click += async (_, _) => await dialog.Launcher.LaunchUriAsync(new Uri("https://github.com/baciany/Noteix"));
  dialog.Content = new StackPanel { Margin = new Thickness(24), Spacing = 15, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center, Children = {
   new Image { Source = new Avalonia.Media.Imaging.Bitmap(Avalonia.Platform.AssetLoader.Open(new Uri("avares://Noteix.Desktop/Assets/Noteix.png"))), Width = 70, Height = 70 },
   new TextBlock { Text = "Noteix", FontSize = 28, FontWeight = Avalonia.Media.FontWeight.Bold, HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center },
   new TextBlock { Text = $"Wersja {Version}", HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center },
   new TextBlock { Text = "Prosty, nowoczesny edytor tekstu." },
   repository, close } };
  await dialog.ShowDialog(this);
 }
 private static Window CreateDialog(string title, double width, double height) => new() { Title = title, Width = width, Height = height, CanResize = false, WindowStartupLocation = WindowStartupLocation.CenterOwner, ShowInTaskbar = false };
}
