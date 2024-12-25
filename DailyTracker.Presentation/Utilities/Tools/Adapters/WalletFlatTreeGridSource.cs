using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Domain.Entities.WalletEntities;

namespace DailyTracker;

public sealed class WalletFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<WalletModel, WalletEntity>
{
    public WalletFlatTreeGridSource(SourceWithIndexMonitor<WalletModel, WalletEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletName"],
                    model => model.Name,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new GridLength(300))),
                [nameof(WalletEntity.Name)]),

            RegisterColumn(
                new TextColumn<WalletModel, double>(
                    LocalizationManager.Instance["WalletCredit"],
                    model => Math.Round(model.Credit, 2),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new GridLength(150))),
                [nameof(WalletEntity.Credit)]),
        ]);
    }
}