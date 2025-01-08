using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Domain.Entities.ShortcutEntities;

namespace DailyTracker;

public sealed class ShortcutFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<ShortcutModel, ShortcutEntity>
{
    public const string shortcutProcessColumnTemplateResourceKey = "ProcessColumnTemplate";

    public ShortcutFlatTreeGridSource(SourceWithIndexMonitor<ShortcutModel, ShortcutEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(
                new TextColumn<ShortcutModel, string>(
                    LocalizationManager.Instance["ShortcutName"],
                    model => model.Name,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.Name)]),

            RegisterColumn(
                new TextColumn<ShortcutModel, string>(
                    LocalizationManager.Instance["ShortcutInfo"],
                    model => model.Info,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.Info)]),

            RegisterColumn(
                new TemplateColumn<ShortcutModel>(
                    LocalizationManager.Instance["ShortcutProcess"],
                    shortcutProcessColumnTemplateResourceKey,
                    options: new TemplateColumnOptions<ShortcutModel>()
                    {
                        MinWidth = new(300)
                    }),
                [nameof(ShortcutEntity.ProcessName)]),

            RegisterColumn(
                new DatetimeColumn<ShortcutModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.LastModified)]),
        ]);
    }
}