using DailyTracker.Application.Wallet.ViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletPage : Page, IPageWithViewModel<WalletViewModel>
{
    public WalletPage()
    {
        InitializeComponent();
    }

    #region ViewModel
    public WalletViewModel ViewModel
    {
        get => (WalletViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(WalletViewModel), typeof(WalletPage), new PropertyMetadata(null));

    #endregion

    public WalletViewModel PageViewModelImpl => ViewModel;
    public Task SetViewModelImpl(WalletViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}
