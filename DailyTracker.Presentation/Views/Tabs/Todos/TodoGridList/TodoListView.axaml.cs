using DailyTracker.Application.Todos.ViewModels.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class TodoListView : UserControl, IPageWithViewModel<TodoGridListViewModel>
{
    public TodoListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(TodoGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public TodoGridListViewModel PageViewModelImpl => DataContext as TodoGridListViewModel;
}
