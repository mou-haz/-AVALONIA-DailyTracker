using DailyTracker.Application.Todos.Models.CheckpointModels;
using DailyTracker.Application.Todos.Models.TodoModels;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Domain.Entities.TodoEntities;

namespace DailyTracker.Views;

public sealed partial class TodoView : DetailsPageWithAuxillarySupport<TodoModel, TodoEntity>
{
    public TodoView()
    {
        InitializeComponent();
    }

    [RelayCommand]
    private void ShowAuxillary(object source) => OnShowAuxillary(source, new());
}