using DailyTracker.Application.Wallet.ViewModel.WalletDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class WalletDetails : UserControl
{
    public WalletDetails()
    {
        InitializeComponent();
    }

    #region ViewModel
    public WalletDetailsViewModel ViewModel
    {
        get => (WalletDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(WalletDetailsViewModel), typeof(WalletDetails), new PropertyMetadata(null));
    #endregion

}