using DailyTracker.MVVM.Process.ViewModels.List;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class ProcessDataGridListView : UserControl, IPageWithViewModel<ProcessDataGridListViewModel>
{
    public ProcessDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(ProcessDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public ProcessDataGridListViewModel PageViewModelImpl => DataContext as ProcessDataGridListViewModel;
}
