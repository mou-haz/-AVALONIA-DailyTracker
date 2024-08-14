using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceView : UserControl, IPageWithViewModel<FinanceDetailsViewModel>
{
    public FinanceView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(FinanceDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public FinanceDetailsViewModel PageViewModelImpl => DataContext as FinanceDetailsViewModel;
}
