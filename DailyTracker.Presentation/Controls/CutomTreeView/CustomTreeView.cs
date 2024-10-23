using Avalonia.Controls.Presenters;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Controls;

public sealed class CustomTreeView : TreeView
{
    protected override Type StyleKeyOverride => typeof(TreeView);

    #region LoadAsyncCommand

    public ICommand LoadAsyncCommand
    {
        get => (ICommand)GetValue(LoadAsyncCommandProperty);
        set => SetValue(LoadAsyncCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> LoadAsyncCommandProperty =
        AvaloniaProperty.Register<CustomTreeView, ICommand>(
            nameof(LoadAsyncCommand));

    #endregion

    #region NodeTappedCommand

    public ICommand NodeTappedCommand
    {
        get => GetValue(NodeTappedCommandProperty);
        set => SetValue(NodeTappedCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> NodeTappedCommandProperty =
        AvaloniaProperty.Register<CustomTreeView, ICommand>(
            nameof(NodeTappedCommand));

    #endregion

    #region PopulationMode

    public LoadType PopulationMode
    {
        get => GetValue(PopulationModeProperty);
        set => SetValue(PopulationModeProperty, value);
    }

    public static readonly StyledProperty<LoadType> PopulationModeProperty =
        AvaloniaProperty.Register<CustomTreeView, LoadType>(
            nameof(PopulationMode));

    #endregion

    #region IsExpandedAtStart

    public bool IsExpandedAtStart
    {
        get => GetValue(IsExpandedAtStartProperty);
        set => SetValue(IsExpandedAtStartProperty, value);
    }

    public static readonly StyledProperty<bool> IsExpandedAtStartProperty =
        AvaloniaProperty.Register<CustomTreeView, bool>(
            nameof(IsExpandedAtStart));

    #endregion

    protected override Control CreateContainerForItemOverride(object? item, int index, object? recycleKey)
    {
        var container = base.CreateContainerForItemOverride(item, index, recycleKey);

        if (container is not TreeViewItem treeItem)
        {
            return container;
        }

        treeItem.GetPropertyChangedObservable(TreeViewItem.IsExpandedProperty).Subscribe(
            args =>
            {
                HandleIsExpandedProperty(args.Sender as TreeViewItem);
            });
        
        treeItem.GetPropertyChangedObservable(TreeViewItem.DataContextProperty).Subscribe(
            args =>
            {
                HandleIsExpandedProperty(args.Sender as TreeViewItem);
            });
        
        treeItem.DoubleTapped += OnTreeItemTapped;
        
        return container;
    }

    private async void HandleIsExpandedProperty(TreeViewItem? sender)
    {
        if (sender is null || !sender.IsExpanded)
        {
            return;
        }

        if (PopulationMode != LoadType.OnDemand)
        {
            return;
        }

        if (sender.DataContext is null)
        {
            return;
        }
        
        if (LoadAsyncCommand is not IAsyncRelayCommand asyncCommand)
        {
            LoadAsyncCommand.TryExecute(sender.DataContext);
            return;
        }

        await asyncCommand.TryExecuteAsync(sender.DataContext).ConfigureAwait(false);
    }

    private void OnTreeItemTapped(object? sender, TappedEventArgs e)
    {
        if (sender is not TreeViewItem treeItem)
        {
            return;
        }

        NodeTappedCommand.TryExecute(treeItem.DataContext);
    }
}