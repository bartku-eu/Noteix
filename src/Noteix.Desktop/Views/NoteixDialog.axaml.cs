using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
namespace Noteix.Desktop.Views;

/// <summary>Dialog with the same custom title bar as the main window. The size is fixed by the caller.</summary>
public partial class NoteixDialog : Window
{
    public const double ChromeHeight = 34;
    public ContentControl Body => DialogBody;
    public ExperimentalAcrylicBorder Acrylic => WindowAcrylic;
    public NoteixDialog()
    {
        InitializeComponent();
        PropertyChanged += (_, e) => { if (e.Property == OffScreenMarginProperty) DialogLayout.Margin = OffScreenMargin; };
        DialogLayout.Margin = OffScreenMargin;
    }
    public void SetTitle(string title) { Title = title; DialogTitleText.Text = title; }
    private void CloseDialog(object? sender, RoutedEventArgs e) => Close();
    // Fixed-size dialog: dragging moves it, double click never maximizes.
    private void DragTitle(object? sender, PointerPressedEventArgs e)
    {
        if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed) return;
        BeginMoveDrag(e); e.Handled = true;
    }
}
