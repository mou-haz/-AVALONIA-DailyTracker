using DailyTracker.Application.Wallet.ViewModels.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class WalletListView : UserControl, IPageWithViewModel<WalletGridListViewModel>
{
    public WalletListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(WalletGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public WalletGridListViewModel PageViewModelImpl => DataContext as WalletGridListViewModel;
}