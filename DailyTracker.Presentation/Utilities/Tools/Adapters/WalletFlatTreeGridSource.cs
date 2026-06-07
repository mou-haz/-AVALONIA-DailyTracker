using DailyTracker.Base.Domain.Enums.Wallet.PayoutFrequencies;
using DailyTracker.Domain.Entities.Wallet;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Wallet.Models;

namespace DailyTracker;

public sealed class WalletFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<WalletModel, WalletEntity>
{
    public WalletFlatTreeGridSource(SourceWithIndexMonitor<WalletModel, WalletEntity> items) : base(items)
    {
        var length1 = new GridLength(1);
        
        var currentPayoutColumn =
            RegisterColumn(
                new DatetimeColumn<WalletModel>(
                    LocalizationManager.Instance["WalletNextPayout"],
                    model => model.CurrentPayout,
                    width: GridLength.Star,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["FixedAsset"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1)),
                [nameof(WalletEntity.CurrentPayout)]);

        var creditColumn = new TextColumn<WalletModel, double>(
            LocalizationManager.Instance["WalletCredit"],
            model => (double)Math.Round(model.Credit, 2),
            width: GridLength.Star,
            options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1));

        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletName"],
                    model => model.Name,
                    width: new(2, GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1)),
                [nameof(WalletEntity.Name)]),

            RegisterColumn(creditColumn, [nameof(WalletEntity.Credit)]),

            RegisterColumn(
                new TextColumn<WalletModel, string?>(
                    LocalizationManager.Instance["WalletFrequency"],
                    model => model.Frequency == null ? LocalizationManager.Instance["FixedAsset"].ToString() : model.Frequency.ToString(),
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1)),
                [nameof(WalletEntity.Frequency)]),

            RegisterColumn(
                new DatetimeColumn<WalletModel>(
                    LocalizationManager.Instance["WalletFirstPayout"],
                    model => model.FirstPayout,
                    width: GridLength.Star,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["FixedAsset"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1)),
                [nameof(WalletEntity.FirstPayout)]),

            currentPayoutColumn,

            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletProfitPercent"],
                    model => model.ProfitString,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>(length1)),
                [nameof(WalletEntity.Profit)])
        ]);

        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(creditColumn, ListSortDirection.Descending);
    }
}