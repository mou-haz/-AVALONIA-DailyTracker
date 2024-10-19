using DailyTracker.Application.Process.ViewModel;
using DailyTracker.Application.Process.ViewModel.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessPage : UserControl, IPageWithViewModel<ProcessViewModel>
{
    public ProcessPage()
    {
        InitializeComponent();
    }

    public ProcessViewModel PageViewModelImpl => DataContext as ProcessViewModel;

    public Task SetViewModelImpl(ProcessViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}