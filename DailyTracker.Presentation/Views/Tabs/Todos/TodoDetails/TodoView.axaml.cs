using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker.Views;

public sealed partial class TodoView : DetailsPageWithAuxillarySupport<TodoModel, TodoEntity>
{
    public TodoView()
    {
        InitializeComponent();
    }
}