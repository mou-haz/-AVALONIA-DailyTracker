using DailyTracker.Application.Wallet.ViewModels.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletPage : UserControl, IPageWithViewModel<WalletViewModel>
{
    public WalletPage()
    {
        InitializeComponent();
    }

    public WalletViewModel PageViewModelImpl => DataContext as WalletViewModel;

    public Task SetViewModelImpl(WalletViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}
