namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutViewModel : GenericModelHomeViewModel<ShortcutModel, ShortcutEntity>
{
    public override string ViewName => Resources.Processes;
    public override IconSource Icon => new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\process_icons\process.png"));

    public ShortcutViewModel(ICommonServices commonServices)
       : base(commonServices)
    {
    }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(ShortcutDataGridListViewModel), "قائمة الاختصارات") { IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(ShortcutDetailsViewModel), "إضافة اختصار جديدة") { IconSource = new(0xE71D) };
        }
    }
}
