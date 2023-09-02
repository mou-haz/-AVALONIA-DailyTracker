namespace DailyTracker.Application.ViewModels;

public sealed partial class NoteDataGridListViewModel : GenericDataGridViewModel<NotesModel, NoteEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notes;

    public NoteDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<NotesModel, NoteEntity> adapter)
       : base(commonServices, adapter)
    {
        CanNavigateToGrid = false;
        CanNavigateToCharting= false;
    }
}