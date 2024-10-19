using DailyTracker.Application.Todos.ViewModels.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class TodoDataGridListView : UserControl, IPageWithViewModel<TodoDataGridListViewModel>
{
    public TodoDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(TodoDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public TodoDataGridListViewModel PageViewModelImpl => DataContext as TodoDataGridListViewModel;
}
