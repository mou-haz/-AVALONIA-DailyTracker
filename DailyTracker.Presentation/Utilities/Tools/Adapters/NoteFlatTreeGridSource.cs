using DailyTracker.Domain.Entities.NoteEntities;
using DailyTracker.MVVM.Notes.Models;

namespace DailyTracker;

public sealed class NoteFlatTreeGridSource : FlatTreeDataGridSourceWithEnumeration<NoteModel, NoteEntity>
{
    public NoteFlatTreeGridSource(SourceWithIndexMonitor<NoteModel, NoteEntity> items) : base(items)
    {
        Columns.AddRange(
        [
            RegisterColumn(new TextColumn<NoteModel, string>(
                    LocalizationManager.Instance["Title"],
                    model => model.Title,
                    width: GridLength.Star,
                    options: TreeDataGridHelpers.GetDefaultTextColumnOptions<NoteModel>(new GridLength(300))),
                [nameof(NoteEntity.Title)]),
        ]);
    }
}