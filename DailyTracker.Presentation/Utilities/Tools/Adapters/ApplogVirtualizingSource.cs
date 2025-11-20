using DailyTracker.Domain.Entities.Applogs;
using DailyTracker.MVVM.Applogs.Models;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;

namespace DailyTracker;

public sealed class ApplogVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<ApplogModel, ApplogEntity> itemsLoader)
    : VirtualizingSource<ApplogModel, ApplogEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<ApplogModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ApplogModel, ApplogEntity> source) => new ApplogFlatTreeGridSource(source);
}