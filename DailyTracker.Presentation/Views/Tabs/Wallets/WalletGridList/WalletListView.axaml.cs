using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker.Views;

public sealed partial class WalletListView : GridListPage<WalletModel, WalletEntity>
{
    public WalletListView()
    {
        InitializeComponent();
    }
}