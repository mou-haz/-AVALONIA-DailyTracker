using DailyTracker.Application.Wallet.ViewModel.WalletDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletView : Page, IPageWithViewModel<WalletDetailsViewModel>
{
    public WalletView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public WalletDetailsViewModel ViewModel
    {
        get => (WalletDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(WalletDetailsViewModel), typeof(WalletView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public Task SetViewModelImpl(WalletDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public WalletDetailsViewModel PageViewModelImpl => ViewModel;
}
