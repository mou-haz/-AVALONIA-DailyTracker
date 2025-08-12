using DailyTracker.Domain.Entities.ProcessEntities;
using DailyTracker.MVVM.Process.ProcessModels;

namespace DailyTracker;

public sealed class ProcessVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ProcessModel, ProcessEntity> itemsLoader)
    : VirtualizingSource<ProcessModel, ProcessEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ProcessModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ProcessModel, ProcessEntity> source) => new ProcessFlatTreeGridSource(source);
}