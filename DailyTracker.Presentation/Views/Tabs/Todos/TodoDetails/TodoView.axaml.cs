using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoView : UserControl, IPageWithViewModel<TodoDetailsViewModel>
{
    public TodoView()
    {
        InitializeComponent();
    }

    public TodoDetailsViewModel PageViewModelImpl => DataContext as TodoDetailsViewModel;

    public Task SetViewModelImpl(TodoDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}