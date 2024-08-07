using DailyTracker.Application.Wallet.ViewModel.WalletListViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletListView : Page, IPageWithViewModel<WalletGridListViewModel>
{
    public WalletListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public WalletGridListViewModel ViewModel
    {
        get => (WalletGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(WalletGridListViewModel), typeof(WalletListView), new PropertyMetadata(null));
    #endregion

    public WalletGridListViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(WalletGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}
