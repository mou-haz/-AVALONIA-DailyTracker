namespace DailyTracker.Application.ViewModels;

public sealed partial class ProcessViewModel : GenericModelHomeViewModel<ProcessModel, ProcessEntity>
{
    public override string ViewName => Resources.Processes;
    public override IconSource Icon => new (new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\process_icons\process.png"));

    public ProcessViewModel(ICommonServices commonServices)
        : base(commonServices)
    { }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(ProcessDataGridListViewModel), "قائمة العمليات") { IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(ProcessDetailsViewModel), "إضافة عملية جديدة") { IconSource = new(0xE71D) };
        }
    }
}
