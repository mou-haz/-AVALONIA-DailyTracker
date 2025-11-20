using DailyTracker.Domain.Entities.Process;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Process.ProcessModels;

namespace DailyTracker;

public sealed class ProcessVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<ProcessModel, ProcessEntity> itemsLoader)
    : VirtualizingSource<ProcessModel, ProcessEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<ProcessModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ProcessModel, ProcessEntity> source) => new ProcessFlatTreeGridSource(source);
}