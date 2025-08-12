using DailyTracker.Domain.Entities.ApplogEntities;
using DailyTracker.MVVM.Applogs.Models;

namespace DailyTracker;

public sealed class ApplogVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ApplogModel, ApplogEntity> itemsLoader)
    : VirtualizingSource<ApplogModel, ApplogEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ApplogModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ApplogModel, ApplogEntity> source) => new ApplogFlatTreeGridSource(source);
}