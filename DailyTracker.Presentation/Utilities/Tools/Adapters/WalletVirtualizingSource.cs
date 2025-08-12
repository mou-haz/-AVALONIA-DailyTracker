using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker;

public sealed class WalletVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<WalletModel, WalletEntity> itemsLoader)
    : VirtualizingSource<WalletModel, WalletEntity>(dispatcherService, itemsLoader)
{
    protected override IList<WalletModel> GetFlatTreeDataGridSource(
        SourceWithIndexMonitor<WalletModel, WalletEntity> source) => new WalletFlatTreeGridSource(source);
}