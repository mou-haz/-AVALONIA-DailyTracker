using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.FinanceEntities;

namespace DailyTracker;

public sealed class FinanceVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<FinanceModel, FinanceEntity> itemsLoader)
    : VirtualizingSource<FinanceModel, FinanceEntity>(dispatcherService, itemsLoader)
{
    protected override IList<FinanceModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<FinanceModel, FinanceEntity> source) => new FinanceFlatTreeGridSource(source);
}