using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker;

public sealed class WalletVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<WalletModel, WalletEntity> itemsLoader)
    : VirtualizingSource<WalletModel, WalletEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<WalletModel> GetFlatTreeDataGridSource(
        SourceWithIndexMonitor<WalletModel, WalletEntity> source) => new WalletFlatTreeGridSource(source);
}