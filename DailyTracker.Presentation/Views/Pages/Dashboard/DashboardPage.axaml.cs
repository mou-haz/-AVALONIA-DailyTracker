using Avalonia.Threading;
using DailyTracker.Application.Dashboard;

namespace DailyTracker.Views;

public sealed partial class DashboardPage : UserControl, IPageWithViewModel<DashboardViewModel>
{
    //TODO: current dashboards should be moved to respective entity homepage , dashboard should have things like linear single indicies 
    // stats ?, also another idea is to introduce something similar to news feed ?/ social media feed? / selective scalping for 
    // specified sites ?
    public DashboardPage()
    {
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