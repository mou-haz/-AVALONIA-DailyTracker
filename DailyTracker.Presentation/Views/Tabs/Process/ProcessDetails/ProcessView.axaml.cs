using DailyTracker.Application.Process.ViewModel.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessView : UserControl, IPageWithViewModel<ProcessDetailsViewModel>
{
    public ProcessView()
    {
        InitializeComponent();
    }

    public ProcessDetailsViewModel PageViewModelImpl => DataContext as ProcessDetailsViewModel;

    public Task SetViewModelImpl(ProcessDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}