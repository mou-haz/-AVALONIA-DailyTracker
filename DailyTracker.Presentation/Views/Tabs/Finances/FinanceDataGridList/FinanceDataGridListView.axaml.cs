using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceDataGridListView : UserControl, IPageWithViewModel<FinanceDataGridListViewModel>
{
    public FinanceDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(FinanceDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public FinanceDataGridListViewModel PageViewModelImpl => DataContext as FinanceDataGridListViewModel;
}
