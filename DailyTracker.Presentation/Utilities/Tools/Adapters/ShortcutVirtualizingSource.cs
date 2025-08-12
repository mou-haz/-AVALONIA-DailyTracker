using DailyTracker.MVVM.Shortcut.Models.ShortcutModels;

namespace DailyTracker;

public sealed class ShortcutVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ShortcutModel, ShortcutEntity> itemsLoader)
    : VirtualizingSource<ShortcutModel, ShortcutEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ShortcutModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ShortcutModel, ShortcutEntity> source) => new ShortcutFlatTreeGridSource(source);
}