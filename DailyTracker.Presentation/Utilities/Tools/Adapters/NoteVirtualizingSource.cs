using DailyTracker.Domain.Entities.Notes;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
using DailyTracker.MVVM.Notes.Models;

namespace DailyTracker;

public sealed class NoteVirtualizingSource(
    IDispatcherService dispatcherService,
    IMessenger messenger,
    ModelItemsSource<NoteModel, NoteEntity> itemsLoader)
    : VirtualizingSource<NoteModel, NoteEntity>(dispatcherService, messenger, itemsLoader)
{
    protected override IList<NoteModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NoteModel, NoteEntity> source) => new NoteFlatTreeGridSource(source);
}