using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker.Views;

public sealed partial class WalletProfitPopup : UserControl
{
    public WalletProfitPopup()
    {
        InitializeComponent();
    }

    private WalletModel Wallet => DataContext as WalletModel;
    private void OnProfitChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        UpdateProfitPercentFromValue();
    }

    private void UpdateProfitPercentFromValue()
    {
        if (DataContext is not WalletModel wallet || profitNumberBox.Value is not { } profit)
        {
            return;
        }

        profitPercentNumberBox.Value = wallet.GetProfitPercent(profit);
    }

    public WalletProfitUpdateData GetProfitUpdateData()
    {
        return WalletProfitUpdateData.Create(Wallet.GetBaseEntity(), payoutsCount);
    }
    
    private int payoutsCount;

    private void OnProfitPercentageChanged(object? sender, NumericUpDownValueChangedEventArgs e)
    {
        if (DataContext is not WalletModel wallet || profitPercentNumberBox.Value is not { } profitPercent)
        {
            return;
        }

        profitNumberBox.Value = wallet.GetProfit(profitPercent);
    }

    private void OnProfitModeChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (profitModeCombobox is null)
        {
            return;
        }
        
        var newPayoutsCount = profitModeCombobox.SelectedItem switch
        {
            ProfitMode.Scheduled => 1,
            ProfitMode.AccumulatedSinceLast => Wallet.Frequency.GetPayoutsCountBetween(Wallet.CurrentPayout.Value,
                DateTime.Now, Wallet.MaturityDate, Wallet.PayoutIntervalInDays),
            _ => 1
        };

        if (payoutsCount != newPayoutsCount)
        {
            payoutsCount = newPayoutsCount;
            UpdateProfitPercentFromValue();
        }
    }
}