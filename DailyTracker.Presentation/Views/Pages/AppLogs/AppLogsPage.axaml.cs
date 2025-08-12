using DailyTracker.MVVM.Applogs;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class AppLogsPage : UserControl, IPageWithViewModel<AppLogsViewModel>
{
    public AppLogsPage()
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