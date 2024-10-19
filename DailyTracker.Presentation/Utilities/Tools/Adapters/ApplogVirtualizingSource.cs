using DailyTracker.Application.Applogs.ApplogModel;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.ApplogEntity;

namespace DailyTracker;

public sealed class ApplogVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ApplogModel, ApplogEntity> itemsLoader)
    : VirtualizingSource<ApplogModel, ApplogEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ApplogModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ApplogModel, ApplogEntity> source) => new ApplogFlatTreeGridSource(source);
}