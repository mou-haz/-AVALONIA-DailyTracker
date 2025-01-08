using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker;

public sealed class TodoVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<TodoModel, TodoEntity> itemsLoader)
    : VirtualizingSource<TodoModel, TodoEntity>(dispatcherService, itemsLoader)
{
    protected override IList<TodoModel>
        GetFlatTreeDataGridSource(SourceWithIndexMonitor<TodoModel, TodoEntity> source) =>
        new TodoFlatTreeGridSource(source);
}