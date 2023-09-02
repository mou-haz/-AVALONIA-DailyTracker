namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutGridListViewModel : GenericListViewModel<ShortcutModel, ShortcutEntity>
{
    public override string ViewName { get; protected set; } = Resources.Shortcuts;

    public ShortcutGridListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }
    
    [ObservableProperty]
    private ObservableCollection<ProcessModel> processSuggested
       = new();

}
