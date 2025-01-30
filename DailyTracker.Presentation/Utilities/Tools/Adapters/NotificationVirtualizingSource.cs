using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker;

public sealed class NotificationVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<NotificationModel, NotificationEntity> itemsLoader)
    : VirtualizingSource<NotificationModel, NotificationEntity>(dispatcherService, itemsLoader)
{
    protected override IList<NotificationModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NotificationModel, NotificationEntity> source) => new NotificationFlatTreeGridSource(source);
}