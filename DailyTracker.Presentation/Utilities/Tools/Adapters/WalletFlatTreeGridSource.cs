using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Base.Domain.Enums.WalletTypes;
using DailyTracker.Domain.Entities.WalletEntities;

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
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>()),
                [nameof(WalletEntity.CurrentPayout)]);

        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletName"],
                    model => model.Name,
                    width: new GridLength(2, GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>()),
                [nameof(WalletEntity.Name)]),

            RegisterColumn(
                new TextColumn<WalletModel, double>(
                    LocalizationManager.Instance["WalletCredit"],
                    model => Math.Round(model.Credit, 2),
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>()),
                [nameof(WalletEntity.Credit)]),
            
            RegisterColumn(
                new TextColumn<WalletModel, PayoutFrequency?>(
                    LocalizationManager.Instance["WalletFrequency"],
                    model => model.Frequency,
                    width: GridLength.Auto),
                [nameof(WalletEntity.Frequency)]),

            RegisterColumn(
                new DatetimeColumn<WalletModel>(
                    LocalizationManager.Instance["WalletFirstPayout"],
                    model => model.FirstPayout,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["FixedAsset"].ToString() ?? string.Empty,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>()),
                [nameof(WalletEntity.FirstPayout)]),
            
            currentPayoutColumn,
            
            RegisterColumn(
                new TextColumn<WalletModel, string>(
                    LocalizationManager.Instance["WalletProfitPercent"],
                    model => model.ProfitString,
                    width: GridLength.Auto,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<WalletModel>()),
                [nameof(WalletEntity.Profit)]),

        ]);
        
        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(currentPayoutColumn, ListSortDirection.Descending);
    }
}