using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Shortcut.Models.ShortcutModels;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.ShortcutEntities;

namespace DailyTracker;

public sealed class ShortcutVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<ShortcutModel, ShortcutEntity> itemsLoader)
    : VirtualizingSource<ShortcutModel, ShortcutEntity>(dispatcherService, itemsLoader)
{
    protected override IList<ShortcutModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<ShortcutModel, ShortcutEntity> source) => new ShortcutFlatTreeGridSource(source);
}