using DailyTracker.Application.Wallets.UpdateWalletProfit.UpdateData;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.SharedUI;

namespace DailyTracker.Views;

public sealed partial class WalletProfitPopup : UserControl
{
    private WalletProfitHelper _helper;
    public WalletProfitPopup(WalletModel wallet)
    {
        InitializeComponent();

        NameLabel.Text = wallet.Name;
        if (wallet.ProfitWalletId == wallet.Id)
        {
            APR_Block.IsVisible = true;
            currentCredit.IsVisible = true;
        }
        
        _helper = new WalletProfitHelper(wallet);
        DataContext = _helper;
    }

    public WalletProfitUpdateData GetProfitUpdateData() => _helper.GetProfitUpdateData();
}