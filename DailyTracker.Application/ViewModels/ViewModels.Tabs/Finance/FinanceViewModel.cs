namespace DailyTracker.Application.ViewModels;

public sealed class FinanceViewModel : GenericModelHomeViewModel<FinanceModel, FinanceEntity>
{
    public override string ViewName => Resources.Finances;
    public override IconSource Icon => new (new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\finances_icons\finances.png"));

    public FinanceViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(FinanceDataGridListViewModel), "قائمة العمليات المالية") {IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(FinanceDetailsViewModel), "إضافة عملية مالية جديدة") {IconSource = new(0xE71D) };
            yield return new NavigationItem(typeof(ChartFlyoutViewModelBase), "احصائيات") { IconSource = new(0xE9D2) , NavigationParameter = typeof(GenericChartFlyoutViewModel<FinanceModel, FinanceEntity>) };
        }
    }
}