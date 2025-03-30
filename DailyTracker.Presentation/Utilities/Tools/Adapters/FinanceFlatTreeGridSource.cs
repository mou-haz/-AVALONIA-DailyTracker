using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Base.Domain.Enums.FinanceType;
using DailyTracker.Domain.Entities.FinanceEntities;

namespace DailyTracker;

public sealed class FinanceFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<FinanceModel, FinanceEntity>
{
    public const string walletColumnTemplateResourceKey = "WalletColumnTemplate";

    public FinanceFlatTreeGridSource(SourceWithIndexMonitor<FinanceModel, FinanceEntity> items) : base(items)
    {
        var doneDateColumn =
            RegisterColumn(
                new DatetimeColumn<FinanceModel>(
                    Base.Domain.Localization.Resources.DoneDate,
                    model => model.DoneDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    nullText: LocalizationManager.Instance["NotDoneYet"].ToString() ?? string.Empty,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(270))),
                [nameof(FinanceEntity.DoneDate)]);

        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["RelatedEntity"],
                    model => model.Relatedentity,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(300))),
                [nameof(FinanceEntity.RelatedDisplayName)]),

            RegisterColumn(
                new TemplateColumn<FinanceModel>(
                    LocalizationManager.Instance["Wallet"],
                    walletColumnTemplateResourceKey,
                    options: new TemplateColumnOptions<FinanceModel>()
                    {
                        MinWidth = new(300)
                    }),
                [nameof(FinanceEntity.WalletName)]),

            RegisterColumn(
                new TextColumn<FinanceModel, FinanceType>(
                    LocalizationManager.Instance["FinanceType"],
                    model => model.Type,
                    width: GridLength.Auto),
                [nameof(FinanceEntity.Type)]),

            RegisterColumn(
                new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["Category"],
                    model => model.Category,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(150))),
                [nameof(FinanceEntity.Category)]),

            RegisterColumn(
                new TextColumn<FinanceModel, double>(
                    LocalizationManager.Instance["Due"],
                    model => Math.Round(model.Due, 2),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(150))),
                [nameof(FinanceEntity.Due)]),

            RegisterColumn(
                new TextColumn<FinanceModel, double>(
                    LocalizationManager.Instance["Paid"],
                    model => Math.Round(model.Paid, 2),
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(150))),
                [nameof(FinanceEntity.Paid)]),

            RegisterColumn(
                new DatetimeColumn<FinanceModel>(
                    LocalizationManager.Instance["Duedate"],
                    model => model.DueDate,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(270))),
                [nameof(FinanceEntity.DueDate)]),

            doneDateColumn,

            RegisterColumn(new DatetimeColumn<FinanceModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(270))),
                [nameof(FinanceEntity.LastModified)]),

            RegisterColumn(new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["Notes"],
                    model => model.Notes,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(350))),
                [nameof(FinanceEntity.Notes)]),

            RegisterColumn(new TextColumn<FinanceModel, string>(
                    LocalizationManager.Instance["Products"],
                    model => model.ProductsSummary,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<FinanceModel>(new GridLength(350))),
                [nameof(FinanceEntity.ProductsSummary)]),
        ]);

        ITreeDataGridSource tdgs = this;
        tdgs.SortBy(doneDateColumn, ListSortDirection.Descending);
    }
}