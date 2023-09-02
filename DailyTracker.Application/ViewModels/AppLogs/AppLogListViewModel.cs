namespace DailyTracker.Application.ViewModels;

public sealed partial class ApplogListViewModel : GenericListViewModel<ApplogModel, ApplogEntity>
{
    public override string ViewName { get; protected set; } = Resources.Logs;

    public ApplogListViewModel(ICommonServices commonServices)
        : base(commonServices) { }
}

public sealed partial class ApplogDataGridListViewModel : GenericDataGridViewModel<ApplogModel, ApplogEntity>
{
    public override string ViewName { get; protected set; } = Resources.Logs;

    public ApplogDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<ApplogModel, ApplogEntity> adapter)
       : base(commonServices, adapter)
    {
    }
}