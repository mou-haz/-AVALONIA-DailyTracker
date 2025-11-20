using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker.Views;

public sealed partial class WalletView : DetailsPageWithAuxillarySupport<WalletModel, WalletEntity>
{
    public WalletView()
    {
        InitializeComponent();
    }
}