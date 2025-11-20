using DailyTracker.Domain.Entities.Todos;
using DailyTracker.MVVM.Todos.Models.Todos;

namespace DailyTracker.Views;

public sealed partial class TodoListView : GridListPage<TodoModel, TodoEntity>
{
    public TodoListView()
    {
        InitializeComponent();
    }
}