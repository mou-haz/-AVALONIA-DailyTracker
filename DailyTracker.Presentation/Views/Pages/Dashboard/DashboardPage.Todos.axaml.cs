using DailyTracker.Application.Dashboard.TodosDashboard;

namespace DailyTracker.Views;

public sealed partial class TodosDashboardPage : UserControl, IPageWithViewModel
{
    public TodosDashboardPage()
    {
        InitializeComponent();
    }

    public object PageViewModel => DataContext;

    public Task SetViewModel(object viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModel(viewModel), DispatcherPriority.Send);
        }

        if (viewModel is not TodosDashboardViewModel _TodosDashboardViewModel)
        {
            return Task.CompletedTask;
        }

        DataContext = _TodosDashboardViewModel;
        return Task.CompletedTask;
    }
}