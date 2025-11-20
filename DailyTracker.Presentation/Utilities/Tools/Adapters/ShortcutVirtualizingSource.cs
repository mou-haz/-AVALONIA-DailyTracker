using DailyTracker.Domain.Entities.Shortcuts;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Shortcut.Models.ShortcutModels;

namespace DailyTracker;

public sealed class ShortcutVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<ShortcutModel, ShortcutEntity> itemsLoader)
    : VirtualizingSource<ShortcutModel, ShortcutEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<ShortcutModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ShortcutModel, ShortcutEntity> source) => new ShortcutFlatTreeGridSource(source);
}