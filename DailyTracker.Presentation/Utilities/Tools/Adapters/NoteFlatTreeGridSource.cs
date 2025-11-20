using DailyTracker.Domain.Entities.Notes;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;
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