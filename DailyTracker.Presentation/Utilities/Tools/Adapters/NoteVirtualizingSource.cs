using DailyTracker.Domain.Entities.NoteEntities;
using DailyTracker.MVVM.Notes.Models;

namespace DailyTracker;

public sealed class NoteVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<NoteModel, NoteEntity> itemsLoader)
    : VirtualizingSource<NoteModel, NoteEntity>(dispatcherService, itemsLoader)
{
    protected override IList<NoteModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NoteModel, NoteEntity> source) => new NoteFlatTreeGridSource(source);
}