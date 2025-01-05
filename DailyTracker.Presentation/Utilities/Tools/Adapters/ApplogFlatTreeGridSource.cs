using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Applogs.Models;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Domain.Entities.ApplogEntities;

namespace DailyTracker;

public sealed class ApplogFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<ApplogModel, ApplogEntity>
{
    public const string applogTypeColumnTemplateResourceKey = "TypeColumnTemplate";

    public ApplogFlatTreeGridSource(SourceWithIndexMonitor<ApplogModel, ApplogEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(new TextColumn<ApplogModel, string>(
                    LocalizationManager.Instance["LogMessage"],
                    model => model.Message,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ApplogModel>(new GridLength(175))),
                [nameof(ApplogEntity.Message)]),

            RegisterColumn(new TemplateColumn<ApplogModel>(
                    LocalizationManager.Instance["LogType"],
                    applogTypeColumnTemplateResourceKey,
                    options: new TemplateColumnOptions<ApplogModel>()
                    {
                        MinWidth = new GridLength(150)
                    }),
                [nameof(ApplogEntity.Type)]),

            RegisterColumn(new DatetimeColumn<ApplogModel>(
                    LocalizationManager.Instance["LogDatetime"],
                    model => model.Datetime,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ApplogModel>(new GridLength(270))),
                [nameof(ApplogEntity.Datetime)])
        ]);
    }
}