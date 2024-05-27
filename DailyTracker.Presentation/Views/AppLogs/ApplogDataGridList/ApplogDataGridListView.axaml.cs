using DailyTracker.Application.Applogs;

namespace DailyTracker.Views;

public sealed partial class ApplogDataGridListView : UserControl, IPageWithViewModel<AppLogsViewModel>
{
    public ApplogDataGridListView()
    {
        InitializeComponent();
    }

    public AppLogsViewModel PageViewModelImpl => DataContext as AppLogsViewModel;

    public Task SetViewModelImpl(AppLogsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}
