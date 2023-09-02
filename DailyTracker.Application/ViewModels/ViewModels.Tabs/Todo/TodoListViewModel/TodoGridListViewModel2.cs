namespace DailyTracker.Application.ViewModels;

public partial class TodoGridListViewModel2 : GenericListViewModel<TodoModel, TodoEntity>
{
    public override string ViewName { get; protected set; } = Resources.Todos;

    public TodoGridListViewModel2(ICommonServices commonServices)
        : base(commonServices)
    { }
    protected override ModelItemsSource<TodoModel, TodoEntity> GetItemsSource() => new TodoModelsItemsSource(_mediator);
}
