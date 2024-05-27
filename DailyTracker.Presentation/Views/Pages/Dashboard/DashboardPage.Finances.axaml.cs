using Avalonia.Threading;
using DailyTracker.Application.Dashboard.FinancesDashboard.FinanceDashboardUseCases;

namespace DailyTracker.Views;

public sealed partial class FinancesDashboardPage : UserControl, IPageWithViewModel
{
    public FinancesDashboardPage()
    {
        InitializeComponent();
        //ViewModel ??= Ioc.Default.GetService<FinancesDashboardViewModel>();
    }

    public object PageViewModel => DataContext;

    public Task SetViewModel(object viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModel(viewModel), DispatcherPriority.Send);
        }

        if (viewModel is FinancesDashboardViewModel _FinancesDashboardViewModel)
        {
            DataContext = _FinancesDashboardViewModel;
        }

        return Task.CompletedTask;
    }
}