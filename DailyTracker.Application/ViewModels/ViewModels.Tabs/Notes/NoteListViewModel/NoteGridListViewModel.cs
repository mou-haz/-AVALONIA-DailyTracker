namespace DailyTracker.Application.ViewModels;

public sealed partial class NoteGridListViewModel : GenericListViewModel<NotesModel, NoteEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notes;

    public NoteGridListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }
}
