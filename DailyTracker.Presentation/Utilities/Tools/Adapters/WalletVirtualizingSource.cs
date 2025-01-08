using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.WalletEntities;

namespace DailyTracker;

public sealed class WalletVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<WalletModel, WalletEntity> itemsLoader)
    : VirtualizingSource<WalletModel, WalletEntity>(dispatcherService, itemsLoader)
{
    protected override IList<WalletModel> GetFlatTreeDataGridSource(
        SourceWithIndexMonitor<WalletModel, WalletEntity> source) => new WalletFlatTreeGridSource(source);
}