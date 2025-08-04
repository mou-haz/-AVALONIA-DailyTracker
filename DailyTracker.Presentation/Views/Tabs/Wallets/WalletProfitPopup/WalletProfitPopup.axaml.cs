using DailyTracker.Application.Wallet.ViewModels.ListViewModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Domain.Entities.WalletEntities;

namespace DailyTracker.Views;

public sealed partial class WalletProfitPopup : UserControl
{
    public WalletProfitPopup()
    {
        InitializeComponent();
    }

    private void OnProfitChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (DataContext is not WalletModel wallet || profitNumberBox.Value is not { } profit)
        {
            return;
        }

        profitPercentNumberBox.Value = (decimal)wallet.GetProfitPercent((double)profit);
    }

    public decimal? GetProfit() => profitNumberBox.Value;

    private void OnProfitPercentageChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (DataContext is not WalletModel wallet || profitPercentNumberBox.Value is not { } profitPercent)
        {
            return;
        }

        profitNumberBox.Value = (decimal)wallet.GetProfit((double)profitPercent);
    }
}