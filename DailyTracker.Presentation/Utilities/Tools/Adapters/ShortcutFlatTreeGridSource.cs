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
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.Name)]),

            RegisterColumn(
                new TextColumn<ShortcutModel, string>(
                    LocalizationManager.Instance["ShortcutInfo"],
                    model => model.Info,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.Info)]),

            RegisterColumn(
                new TemplateColumn<ShortcutModel>(
                    LocalizationManager.Instance["ShortcutProcess"],
                    shortcutProcessColumnTemplateResourceKey,
                    width: GridLength.Star,
                    options: new TemplateColumnOptions<ShortcutModel>()
                    {
                        MinWidth = new(300)
                    }),
                [nameof(ShortcutEntity.ProcessName)]),

            RegisterColumn(
                new DatetimeColumn<ShortcutModel>(
                    LocalizationManager.Instance["LastModified"],
                    model => model.LastModified!.Value,
                    width: GridLength.Star,
                    displayFormat: "yyyy - MMM - dd, hh:mm tt dddd",
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<ShortcutModel>(new GridLength(300))),
                [nameof(ShortcutEntity.LastModified)]),
        ]);
    }
}