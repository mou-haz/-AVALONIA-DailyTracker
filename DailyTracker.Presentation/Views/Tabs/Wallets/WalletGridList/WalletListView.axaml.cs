using DailyTracker.Application.Wallet.ViewModels.ListViewModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Domain.Entities.WalletEntities;

namespace DailyTracker.Views;

public sealed partial class WalletListView : GridListPage<WalletModel, WalletEntity>
{
    public WalletListView()
    {
        InitializeComponent();
    }
}