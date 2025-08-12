using DailyTracker.MVVM.Notifications.Models.NotificationModels;

namespace DailyTracker;

public sealed class NotificationVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<NotificationModel, NotificationEntity> itemsLoader)
    : VirtualizingSource<NotificationModel, NotificationEntity>(dispatcherService, itemsLoader)
{
    protected override IList<NotificationModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NotificationModel, NotificationEntity> source) => new NotificationFlatTreeGridSource(source);
}