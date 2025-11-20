using DailyTracker.Domain.Entities.Todos;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Todos.Models.Todos;

namespace DailyTracker;

public sealed class TodoVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<TodoModel, TodoEntity> itemsLoader)
    : VirtualizingSource<TodoModel, TodoEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<TodoModel>
        GetFlatTreeDataGridSource(SourceWithIndexMonitor<TodoModel, TodoEntity> source) =>
        new TodoFlatTreeGridSource(source);
}