using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Process.ProcessModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.ProcessEntities;

namespace DailyTracker;

public sealed class ProcessVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ProcessModel, ProcessEntity> itemsLoader)
    : VirtualizingSource<ProcessModel, ProcessEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ProcessModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ProcessModel, ProcessEntity> source) => new ProcessFlatTreeGridSource(source);
}