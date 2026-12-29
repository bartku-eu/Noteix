using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.VisualTree;
using AvaloniaEdit.Editing;
using Noteix.Core;
using Noteix.Desktop.ViewModels;
using Noteix.Desktop.Views;
using Noteix.Editor;

namespace Noteix.Core.Tests;

public sealed class DocumentGutterTests
{
    [AvaloniaFact]
    public void GutterLeavesBreathingRoomAndHasNoHeavySeparator()
    {
        var root = Path.Combine(Path.GetTempPath(), "Noteix-gutter-" + Guid.NewGuid());
        Directory.CreateDirectory(root);
        try
        {
            var window = new MainWindow(new SettingsStore(Path.Combine(root, "settings.json"))) { DataContext = new MainWindowViewModel() };
            window.Show();
            try
            {
                var vm = (MainWindowViewModel)window.DataContext!;
                vm.OpenDocument(new DocumentBuffer(new LoadedText(Path.Combine(root, "a.cs"), new("using System;\nclass A {}", TextEncoding.Utf8, false, LineEnding.Lf), "h")));
                window.UpdateLayout(); Avalonia.Threading.Dispatcher.UIThread.RunJobs(); window.UpdateLayout();
                var pane = window.FindControl<DocumentPane>("DocumentView")!;
                var editor = pane.Editor;
                var numbers = editor.GetVisualDescendants().OfType<LineNumberMargin>().Single();
                var textView = editor.TextArea.TextView;
                var numbersRight = numbers.TranslatePoint(new Point(numbers.Bounds.Width, 0), editor)!.Value.X;
                var codeLeft = textView.TranslatePoint(default, editor)!.Value.X;
                Assert.True(codeLeft - numbersRight >= 12, $"gutter gap={codeLeft - numbersRight:F1} (numbersRight={numbersRight:F1}, codeLeft={codeLeft:F1})");
                var separator = editor.GetVisualDescendants().OfType<Avalonia.Controls.Shapes.Line>().SingleOrDefault();
                if (separator is not null)
                    Assert.True(!separator.IsEffectivelyVisible || (separator.Opacity <= 0.35 && separator.StrokeThickness <= 1), "vertical gutter separator should be hidden or subtle");
                Assert.Equal(15, editor.Padding.Left);
                Assert.Equal(15, editor.Padding.Right);
            }
            finally { window.Close(); }
        }
        finally { Directory.Delete(root, true); }
    }
}
