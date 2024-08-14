using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceListView : UserControl, IPageWithViewModel<FinanceGridListViewModel>
{
    public FinanceListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(FinanceGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public FinanceGridListViewModel PageViewModelImpl => (FinanceGridListViewModel)DataContext;
}
