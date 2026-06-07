using DailyTracker.Base.Domain.Enums.Finance;
using DailyTracker.Domain.Entities.Finances;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Finances.Models.Finance;

namespace DailyTracker;

public sealed class FinanceFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<FinanceModel, FinanceEntity>
{
    public const string WalletColumnTemplateResourceKey = "WalletColumnTemplate";

    public FinanceFlatTreeGridSource(SourceWithIndexMonitor<FinanceModel, FinanceEntity> items) : base(items)
    {
        var length1 = new GridLength(1);
        
        var doneDateColumn =
            RegisterColumn(
                new DatetimeColumn<FinanceModel>(
                    Base.Domain.Localization.Resources.DoneDate,
                    model => model.DoneDate,
                    width: new GridLength(3,  GridUnitType.Star),
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotDoneYet"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.DoneDate)]);

        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["RelatedEntity"],
                    model => model.Relatedentity,
                    width: new GridLength(3,  GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.RelatedDisplayName)]),

            RegisterColumn(
                new TemplateColumn<FinanceModel>(
                    LocalizationManager.Instance["Wallet"],
                    WalletColumnTemplateResourceKey,
                    width: new GridLength(2,  GridUnitType.Star),
                    options: new TemplateColumnOptions<FinanceModel>()
                    {
                        MinWidth = length1
                    }),
                [nameof(FinanceEntity.WalletName)]),

            RegisterColumn(
                new TextColumn<FinanceModel, FinanceType>(
                    LocalizationManager.Instance["FinanceType"],
                    model => model.Type,
                    width: GridLength.Star),
                [nameof(FinanceEntity.Type)]),

            RegisterColumn(
                new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["Category"],
                    model => model.Category,
                    width: new GridLength(2,  GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.Category)]),

            RegisterColumn(
                new TextColumn<FinanceModel, double>(
                    LocalizationManager.Instance["Due"],
                    model => (double)Math.Round(model.Due, 2),
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.Due)]),

            RegisterColumn(
                new TextColumn<FinanceModel, double>(
                    LocalizationManager.Instance["Paid"],
                    model => (double)Math.Round(model.Paid, 2),
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.Paid)]),

            RegisterColumn(
                new DatetimeColumn<FinanceModel>(
                    LocalizationManager.Instance["Duedate"],
                    model => model.DueDate,
                    width: new GridLength(3,  GridUnitType.Star),
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.DueDate)]),

            doneDateColumn,

            RegisterColumn(new DatetimeColumn<FinanceModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    width: new GridLength(3,  GridUnitType.Star),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(length1)),
                [nameof(FinanceEntity.LastModified)]),
        ]);

        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(doneDateColumn, ListSortDirection.Descending);
    }
}