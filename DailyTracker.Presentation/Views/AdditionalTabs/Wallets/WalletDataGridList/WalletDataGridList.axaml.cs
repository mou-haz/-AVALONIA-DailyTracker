using DailyTracker.Application.Wallet.ViewModel.WalletListViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletDataGridList : UserControl
{
    public WalletDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public WalletDataGridListViewModel ViewModel
    {
        get => (WalletDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(WalletDataGridListViewModel), typeof(WalletDataGridList), new PropertyMetadata(null));
    #endregion

}
