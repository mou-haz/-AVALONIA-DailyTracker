using DailyTracker.Base.Application.Extensions.Commands;

namespace DailyTracker;

public static class TreeViewItemExtensions
{
    public static readonly StyledProperty<IRelayCommand<object>> LoadingCommandProperty =
        AvaloniaProperty.RegisterAttached<TreeViewItem, IRelayCommand<object>>(
            "LoadingCommand",
            typeof(TreeViewItemExtensions));

    public static IRelayCommand<object> GetLoadingCommand(TreeViewItem item) => item.GetValue(LoadingCommandProperty);

    public static void SetLoadingCommand(TreeViewItem item, IRelayCommand<object> value)
    {
        item.SetValue(LoadingCommandProperty, value);
        OnLoadingCommandChanged(item);
    }

    private static void OnLoadingCommandChanged(TreeViewItem item)
    {
        item.GetPropertyChangedObservable(TreeViewItem.IsExpandedProperty).Subscribe(
            args =>
            {
                HandleIsExpandedProperty(args.Sender as TreeViewItem); 
            });
    }

    private async static void HandleIsExpandedProperty(TreeViewItem? sender)
    {
        if (sender is null)
        {
            return;
        }

        var LoadAsyncCommand = GetLoadingCommand(sender);

        if (LoadAsyncCommand is not IAsyncRelayCommand asyncCommand)
        {
            LoadAsyncCommand.TryExecute(sender.DataContext);
            return;
        }

        await asyncCommand.TryExecuteAsync(sender.DataContext).ConfigureAwait(false);
    }
}