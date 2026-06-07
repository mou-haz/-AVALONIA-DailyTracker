using DailyTracker.Domain.Entities.Todos;
using DailyTracker.MVVM.Todos.Models.Todos;

namespace DailyTracker.Views;

public sealed partial class TodoView : DetailsPageWithAuxillarySupport<TodoModel, TodoEntity>
{
    public AvaloniaOnlyOneExpandingChecker ExpanderChecker { get; } = new();
    
    public TodoView()
    {
        InitializeComponent();
        
        Resources["CheckpointsGridState"] = new SubItemsContainerWithExpanderStateHolder()
        {
            ExpanderChecker = ExpanderChecker
        };
    }
}