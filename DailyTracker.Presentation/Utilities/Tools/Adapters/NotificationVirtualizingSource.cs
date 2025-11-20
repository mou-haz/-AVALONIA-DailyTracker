using DailyTracker.Domain.Entities.Notifications;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;

namespace DailyTracker;

public sealed class NotificationVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<NotificationModel, NotificationEntity> itemsLoader)
    : VirtualizingSource<NotificationModel, NotificationEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<NotificationModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NotificationModel, NotificationEntity> source) => new NotificationFlatTreeGridSource(source);
}