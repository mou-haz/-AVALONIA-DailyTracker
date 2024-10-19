using DailyTracker.Application.Wallet.ViewModels.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletView : UserControl, IPageWithViewModel<WalletDetailsViewModel>
{
    public WalletView()
    {
        InitializeComponent();
    }

    public WalletDetailsViewModel PageViewModelImpl => DataContext as WalletDetailsViewModel;

    public Task SetViewModelImpl(WalletDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}