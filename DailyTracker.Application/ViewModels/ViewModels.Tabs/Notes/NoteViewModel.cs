namespace DailyTracker.Application.ViewModels;

public sealed class NoteViewModel : GenericModelHomeViewModel<NotesModel, NoteEntity>
{
    public override string ViewName => Resources.Notes;
    public override IconSource Icon => new (new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\notes_icons\notes.png"));

    public NoteViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(NoteDataGridListViewModel), "قائمة الملاحظات") { IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(NoteDetailsViewModel), "إضافة ملاحظة جديدة") {IconSource = new(0xE71D) };
        }
    }
}
