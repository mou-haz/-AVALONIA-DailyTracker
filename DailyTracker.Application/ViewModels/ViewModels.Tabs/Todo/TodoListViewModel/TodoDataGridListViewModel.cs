namespace DailyTracker.Application.ViewModels;

public partial class TodoDataGridListViewModel : GenericDataGridViewModel<TodoModel, TodoEntity>
{
    public override string ViewName { get; protected set; } = Resources.Todos;

    public TodoDataGridListViewModel(ICommonServices commonServices,IInfiniteAsyncSourceAdapter<TodoModel,TodoEntity> adapter)
       : base(commonServices,adapter)
    {
    }
}
