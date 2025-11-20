using DailyTracker.Base.Domain.Enums.Wallet.PayoutFrequencies;
using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker;

public sealed class WalletFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<WalletModel, WalletEntity>
{
    public WalletFlatTreeGridSource(SourceWithIndexMonitor<WalletModel, WalletEntity> items) : base(items)
    {
        var currentPayoutColumn =
            RegisterColumn(
                new DatetimeColumn<WalletModel>(
                    LocalizationManager.Instance["WalletNextPayout"],
                    model => model.CurrentPayout,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["FixedAsset"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new(150))),
                [nameof(WalletEntity.CurrentPayout)]);

        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletName"],
                    model => model.Name,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new(150))),
                [nameof(WalletEntity.Name)]),

            RegisterColumn(
                new TextColumn<WalletModel, double>(
                    LocalizationManager.Instance["WalletCredit"],
                    model => (double)Math.Round(model.Credit, 2),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new(150))),
                [nameof(WalletEntity.Credit)]),

            RegisterColumn(
                new TextColumn<WalletModel, PayoutFrequency?>(
                    LocalizationManager.Instance["WalletFrequency"],
                    model => model.Frequency),
                [nameof(WalletEntity.Frequency)]),

            RegisterColumn(
                new DatetimeColumn<WalletModel>(
                    LocalizationManager.Instance["WalletFirstPayout"],
                    model => model.FirstPayout,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["FixedAsset"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new(150))),
                [nameof(WalletEntity.FirstPayout)]),

            currentPayoutColumn,

            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletProfitPercent"],
                    model => model.ProfitString,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(new(150))),
                [nameof(WalletEntity.Profit)])
        ]);

        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(currentPayoutColumn, ListSortDirection.Descending);
    }
}