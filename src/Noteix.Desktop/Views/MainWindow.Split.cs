using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using Noteix.Desktop.ViewModels;
namespace Noteix.Desktop.Views;

public partial class MainWindow
{
    private DocumentPane ActiveView => DataContext is MainWindowViewModel { SelectedWorkspace.RightActive: true } ? RightDocumentView : DocumentView;
    private Control? leftStatus, rightStatus;
    private MainWindowViewModel? splitModel;
    private HomeWorkspaceViewModel? splitWorkspace;
    private bool syncingScroll;
    private void InitializeSplitIntegration()
    {
        leftStatus = DocumentView.DetachStatus(); rightStatus = RightDocumentView.DetachStatus(); UnifiedStatus.Content = leftStatus;
        DataContextChanged += (_, _) =>
        {
            if (splitModel is not null) splitModel.PropertyChanged -= SelectedSplitChanged;
            splitModel = DataContext as MainWindowViewModel;
            if (splitModel is not null) splitModel.PropertyChanged += SelectedSplitChanged;
            BindSplitWorkspace();
        };
        ProjectTree.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (e.GetCurrentPoint(ProjectTree).Properties.IsRightButtonPressed)
            {
                suppressProjectOpen = true;
                Avalonia.Threading.Dispatcher.UIThread.Post(() => suppressProjectOpen = false);
            }
        }, RoutingStrategies.Tunnel);
        LeftHost.AddHandler(PointerPressedEvent, (_, _) => Activate(false), RoutingStrategies.Tunnel);
        RightHost.AddHandler(PointerPressedEvent, (_, _) => Activate(true), RoutingStrategies.Tunnel);
        LeftHost.AddHandler(PointerWheelChangedEvent, (_, _) => Activate(false), RoutingStrategies.Tunnel);
        RightHost.AddHandler(PointerWheelChangedEvent, (_, _) => Activate(true), RoutingStrategies.Tunnel);
        DocumentView.GotFocus += (_, _) => Activate(false); RightDocumentView.GotFocus += (_, _) => Activate(true);
        DocumentView.Editor.TextArea.TextView.ScrollOffsetChanged += (_, _) => SyncScroll(DocumentView, RightDocumentView);
        RightDocumentView.Editor.TextArea.TextView.ScrollOffsetChanged += (_, _) => SyncScroll(RightDocumentView, DocumentView);
        Closed += (_, _) => { ReleaseComparison(); DocumentView.ReleaseResources(); RightDocumentView.ReleaseResources(); if (splitModel is not null) splitModel.PropertyChanged -= SelectedSplitChanged; if (splitWorkspace is not null) splitWorkspace.PropertyChanged -= SplitChanged; };
    }
    private void SelectedSplitChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName == nameof(MainWindowViewModel.SelectedWorkspace)) BindSplitWorkspace(); }
    private void BindSplitWorkspace()
    {
        if (splitWorkspace is not null) splitWorkspace.PropertyChanged -= SplitChanged;
        splitWorkspace = splitModel?.SelectedWorkspace;
        if (splitWorkspace is not null) splitWorkspace.PropertyChanged += SplitChanged;
        UpdateSplit(); BindComparisonWorkspace();
    }
    private void SplitChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(HomeWorkspaceViewModel.IsSplit) or nameof(HomeWorkspaceViewModel.RightActive) or nameof(HomeWorkspaceViewModel.SynchronizeScrolling)) UpdateSplit(); }
    private void UpdateSplit()
    {
        var workspace = splitWorkspace;
        UnifiedStatus.Content = workspace?.RightActive == true ? rightStatus : leftStatus;
        LeftHeader.BorderBrush = workspace?.RightActive != true ? Brushes.DodgerBlue : Brushes.Transparent;
        RightHeader.BorderBrush = workspace?.RightActive == true ? Brushes.DodgerBlue : Brushes.Transparent;
        SyncScrollButton.Opacity = workspace?.SynchronizeScrolling == true ? 1 : 0.45;
        ToolTip.SetTip(SyncScrollButton, workspace?.SynchronizeScrolling == true ? "Synchronizacja przewijania włączona" : "Synchronizacja przewijania wyłączona");
    }
    private void Activate(bool right) { if (!ioBusy && splitWorkspace is { } workspace) workspace.RightActive = right && workspace.IsSplit; }
    private void ToggleSplit(object? sender, RoutedEventArgs e)
    {
        if (ioBusy || splitWorkspace is not { } workspace) return;
        DocumentView.SavePosition(); RightDocumentView.SavePosition();
        if (workspace.IsSplit) workspace.ClosePanel(true); else workspace.Split();
    }
    private void CloseLeftPanel(object? sender, RoutedEventArgs e) { if (!ioBusy && splitWorkspace is { } workspace) { DocumentView.SavePosition(); RightDocumentView.SavePosition(); workspace.ClosePanel(false); } }
    private void CloseRightPanel(object? sender, RoutedEventArgs e) { if (!ioBusy && splitWorkspace is { } workspace) { RightDocumentView.SavePosition(); workspace.ClosePanel(true); } }
    private void ToggleScrollSync(object? sender, RoutedEventArgs e)
    {
        if (splitWorkspace is not { IsSplit: true } workspace) return;
        workspace.SynchronizeScrolling = !workspace.SynchronizeScrolling;
        if (workspace.SynchronizeScrolling) SyncScroll(ActiveView, ActiveView == DocumentView ? RightDocumentView : DocumentView);
    }
    private void SyncScroll(DocumentPane source, DocumentPane target)
    {
        if (syncingScroll || splitWorkspace is not { IsSplit: true, SynchronizeScrolling: true } || source != ActiveView) return;
        var maximum = Math.Max(0, source.Editor.ExtentHeight - source.Editor.ViewportHeight);
        var targetMaximum = Math.Max(0, target.Editor.ExtentHeight - target.Editor.ViewportHeight);
        var offset = maximum <= 0 ? 0 : Math.Clamp(source.Editor.VerticalOffset / maximum, 0, 1) * targetMaximum;
        if (Math.Abs(target.Editor.VerticalOffset - offset) < 0.5) return;
        syncingScroll = true;
        try { target.ScrollToOffsets(target.Editor.HorizontalOffset, offset); }
        finally { syncingScroll = false; }
    }
}
