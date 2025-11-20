using DailyTracker.Domain.Entities.Finances;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Finances.Models.FinanceModels;

namespace DailyTracker;

public sealed class FinanceVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<FinanceModel, FinanceEntity> itemsLoader)
    : VirtualizingSource<FinanceModel, FinanceEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<FinanceModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<FinanceModel, FinanceEntity> source) => new FinanceFlatTreeGridSource(source);
}