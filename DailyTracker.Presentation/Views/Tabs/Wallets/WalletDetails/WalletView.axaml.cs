using DailyTracker.Application.Wallet.ViewModels.DetailsViewModel;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Domain.Entities.WalletEntities;

namespace DailyTracker.Views;

public sealed partial class WalletView : DetailsPageWithAuxillarySupport<WalletModel, WalletEntity>
{
    public WalletView()
    {
        InitializeComponent();
    }
}