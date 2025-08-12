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