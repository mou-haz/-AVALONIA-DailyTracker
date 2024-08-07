using DailyTracker.Application.Wallet.ViewModel.WalletListViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletList : UserControl
{
    public WalletList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public WalletGridListViewModel ViewModel
    {
        get => (WalletGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(WalletGridListViewModel), typeof(WalletList), new PropertyMetadata(null));
    #endregion

}
