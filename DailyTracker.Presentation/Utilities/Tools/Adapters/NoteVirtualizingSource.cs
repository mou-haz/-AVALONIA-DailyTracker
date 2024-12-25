using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Application.Notes.Models;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Domain.Entities.NoteEntities;

namespace DailyTracker;

public sealed class NoteVirtualizingSource(
    IDispatcherService dispatcherService,
    ModelItemsSource<NoteModel, NoteEntity> itemsLoader)
    : VirtualizingSource<NoteModel, NoteEntity>(dispatcherService, itemsLoader)
{
    protected override IList<NoteModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<NoteModel, NoteEntity> source) => new NoteFlatTreeGridSource(source);
}