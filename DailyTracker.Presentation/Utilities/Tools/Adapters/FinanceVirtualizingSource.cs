using DailyTracker.MVVM.Finances.Models.FinanceModels;

namespace DailyTracker;

public sealed class FinanceVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<FinanceModel, FinanceEntity> itemsLoader)
    : VirtualizingSource<FinanceModel, FinanceEntity>(dispatcherService, itemsLoader)
{
    protected override IList<FinanceModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<FinanceModel, FinanceEntity> source) => new FinanceFlatTreeGridSource(source);
}