namespace DailyTracker.Application.ViewModels;

public sealed partial class TodoViewModel : GenericModelHomeViewModel<TodoModel, TodoEntity>
{
    public override string ViewName => Resources.Todos;

    public override IconSource Icon => new (new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\todo_icons\todo.png"));

    public TodoViewModel(ICommonServices commonServices)
        : base(commonServices) { }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(TodoDataGridListViewModel), "قائمة المهام") {IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(TodoDetailsViewModel),"إضافة مهمة جديدة") {IconSource = new(0xE71D) };
            yield return new NavigationItem(typeof(ChartFlyoutViewModelBase), "احصائيات") { IconSource = new(0xE9D2), NavigationParameter = typeof(GenericChartFlyoutViewModel<TodoModel, TodoEntity>) };
            yield return new NavigationItem(typeof(TodoSchedulerViewModel), "جدول زمني") {IconSource = new(0xEC92) };
#if DEBUG
            yield return new NavigationItem(typeof(TodoGridListViewModel),"[تحت التجربة] قائمة المهام") { IconSource = new(0xF82F) };
            yield return new NavigationItem(typeof(TodoGridListViewModel2),"[تحت التجربة] قائمة المهام") { IconSource = new(0xF83F) };
#endif
        }
    }
}