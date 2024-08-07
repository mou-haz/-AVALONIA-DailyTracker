using DailyTracker.Application.Wallet.ViewModel.WalletListViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletDataGridListView : Page, IPageWithViewModel<WalletDataGridListViewModel>
{
    public WalletDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public WalletDataGridListViewModel ViewModel
    {
        get => (WalletDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(WalletDataGridListViewModel), typeof(WalletDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(WalletDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public WalletDataGridListViewModel PageViewModelImpl =>ViewModel;
}
