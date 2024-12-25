using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Domain.Entities.NoteEntities;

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