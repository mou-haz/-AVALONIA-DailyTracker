using DailyTracker.Application.Dashboard;

namespace DailyTracker.Views;

public sealed partial class DashboardPage : UserControl, IPageWithViewModel<DashboardViewModel>
{
    public DashboardPage( /*DashboardViewModel viewModel*/)
    {
        //DataContext = viewModel;
        InitializeComponent();
    }

    public DashboardViewModel PageViewModelImpl => DataContext as DashboardViewModel;

    public Task SetViewModelImpl(DashboardViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}