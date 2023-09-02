namespace DailyTracker.Application.ViewModels;

public partial class TodoGridListViewModel : GenericListViewModel<TodoModel, TodoEntity>
{
    public override string ViewName { get; protected set; } = Resources.Todos;

    public TodoGridListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }

    protected override ModelItemsSource<TodoModel, TodoEntity> GetItemsSource() => new TodoModelsItemsSource(_mediator);
}
