using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker.Views;

public sealed partial class TodoListView : GridListPage<TodoModel, TodoEntity>
{
    public TodoListView()
    {
        InitializeComponent();
    }
}