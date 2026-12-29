using System.ComponentModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Noteix.Core;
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
        PanelSplitter.AddHandler(PointerReleasedEvent, (_, _) => SaveSplitSizes(), RoutingStrategies.Tunnel);
        DocumentView.Editor.TextArea.TextView.ScrollOffsetChanged += (_, _) => SyncScroll(DocumentView, RightDocumentView);
        RightDocumentView.Editor.TextArea.TextView.ScrollOffsetChanged += (_, _) => SyncScroll(RightDocumentView, DocumentView);
        Closed += (_, _) => { ReleaseComparison(); DocumentView.ReleaseResources(); RightDocumentView.ReleaseResources(); if (splitModel is not null) splitModel.PropertyChanged -= SelectedSplitChanged; if (splitWorkspace is not null) splitWorkspace.PropertyChanged -= SplitChanged; };
    }
    private void SelectedSplitChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName == nameof(MainWindowViewModel.SelectedWorkspace)) BindSplitWorkspace(); }
    private SplitOrientation? appliedOrientation;
    private bool? appliedSplit;
    private void BindSplitWorkspace()
    {
        if (splitWorkspace is not null) splitWorkspace.PropertyChanged -= SplitChanged;
        splitWorkspace = splitModel?.SelectedWorkspace; appliedOrientation = null; appliedSplit = null;
        if (splitWorkspace is not null) splitWorkspace.PropertyChanged += SplitChanged;
        UpdateSplit(); BindComparisonWorkspace();
    }
    private void SplitChanged(object? sender, PropertyChangedEventArgs e) { if (e.PropertyName is nameof(HomeWorkspaceViewModel.IsSplit) or nameof(HomeWorkspaceViewModel.RightActive) or nameof(HomeWorkspaceViewModel.SynchronizeScrolling) or nameof(HomeWorkspaceViewModel.SplitOrientation)) UpdateSplit(); }
    private void UpdateSplit()
    {
        var workspace = splitWorkspace;
        ApplySplitOrientation(workspace);
        UnifiedStatus.Content = workspace?.RightActive == true ? rightStatus : leftStatus;
        SplitVerticalButton.Classes.Set("split-active", workspace is { IsSplit: true, SplitOrientation: SplitOrientation.Vertical });
        SplitHorizontalButton.Classes.Set("split-active", workspace is { IsSplit: true, SplitOrientation: SplitOrientation.Horizontal });
        LeftHeader.BorderBrush = workspace?.RightActive != true ? Brushes.DodgerBlue : Brushes.Transparent;
        RightHeader.BorderBrush = workspace?.RightActive == true ? Brushes.DodgerBlue : Brushes.Transparent;
    }
    private void ApplySplitOrientation(HomeWorkspaceViewModel? workspace)
    {
        var orientation = workspace?.SplitOrientation ?? SplitOrientation.Vertical;
        var isSplit = workspace?.IsSplit ?? false;
        if (appliedOrientation == orientation && appliedSplit == isSplit) return;
        appliedOrientation = orientation; appliedSplit = isSplit;
        var vertical = orientation == SplitOrientation.Vertical;
        SplitLayout.ColumnDefinitions.Clear(); SplitLayout.RowDefinitions.Clear();
        var leftSize = workspace?.LeftSize ?? new GridLength(1, GridUnitType.Star);
        var rightSize = isSplit ? workspace?.RightSize ?? new GridLength(1, GridUnitType.Star) : new GridLength(0);
        if (vertical)
        {
            var left = new ColumnDefinition { Width = leftSize, MinWidth = 70 };
            var right = new ColumnDefinition { Width = rightSize, MinWidth = 0 };
            if (workspace is not null) { left.Bind(ColumnDefinition.WidthProperty, new Binding(nameof(HomeWorkspaceViewModel.LeftSize)) { Source = workspace, Mode = BindingMode.TwoWay }); right.Bind(ColumnDefinition.WidthProperty, new Binding(nameof(HomeWorkspaceViewModel.RightSize)) { Source = workspace, Mode = BindingMode.TwoWay }); }
            SplitLayout.ColumnDefinitions.Add(left);
            SplitLayout.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(0, GridUnitType.Auto) });
            SplitLayout.ColumnDefinitions.Add(right);
            Grid.SetColumn(LeftHost, 0); Grid.SetRow(LeftHost, 0);
            Grid.SetColumn(PanelSplitter, 1); Grid.SetRow(PanelSplitter, 0);
            Grid.SetColumn(RightHost, 2); Grid.SetRow(RightHost, 0);
            PanelSplitter.ResizeDirection = GridResizeDirection.Columns; PanelSplitter.Width = 6; PanelSplitter.Height = double.NaN;
        }
        else
        {
            var top = new RowDefinition { Height = leftSize, MinHeight = 70 };
            var bottom = new RowDefinition { Height = rightSize, MinHeight = 0 };
            if (workspace is not null) { top.Bind(RowDefinition.HeightProperty, new Binding(nameof(HomeWorkspaceViewModel.LeftSize)) { Source = workspace, Mode = BindingMode.TwoWay }); bottom.Bind(RowDefinition.HeightProperty, new Binding(nameof(HomeWorkspaceViewModel.RightSize)) { Source = workspace, Mode = BindingMode.TwoWay }); }
            SplitLayout.RowDefinitions.Add(top);
            SplitLayout.RowDefinitions.Add(new RowDefinition { Height = new GridLength(0, GridUnitType.Auto) });
            SplitLayout.RowDefinitions.Add(bottom);
            Grid.SetColumn(LeftHost, 0); Grid.SetRow(LeftHost, 0);
            Grid.SetColumn(PanelSplitter, 0); Grid.SetRow(PanelSplitter, 1);
            Grid.SetColumn(RightHost, 0); Grid.SetRow(RightHost, 2);
            PanelSplitter.ResizeDirection = GridResizeDirection.Rows; PanelSplitter.Width = double.NaN; PanelSplitter.Height = 6;
        }
        PanelSplitter.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Stretch;
        PanelSplitter.VerticalAlignment = Avalonia.Layout.VerticalAlignment.Stretch;
    }
    private void SaveSplitSizes()
    {
        if (splitWorkspace is not { IsSplit: true } workspace) return;
        var vertical = workspace.SplitOrientation == SplitOrientation.Vertical;
        var first = vertical ? LeftHost.Bounds.Width : LeftHost.Bounds.Height;
        var second = vertical ? RightHost.Bounds.Width : RightHost.Bounds.Height;
        if (first + second <= 1) return;
        var ratio = Math.Clamp(first / (first + second), 0.1, 0.9);
        workspace.LeftSize = new GridLength(ratio, GridUnitType.Star);
        workspace.RightSize = new GridLength(1 - ratio, GridUnitType.Star);
    }
    private void SetSplitOrientation(SplitOrientation orientation)
    {
        if (ioBusy || splitWorkspace is not { } workspace) return;
        DocumentView.SavePosition(); RightDocumentView.SavePosition();
        if (!workspace.IsSplit) workspace.Split();
        workspace.SplitOrientation = orientation;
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
