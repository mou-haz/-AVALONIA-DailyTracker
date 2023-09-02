namespace DailyTracker.Application.ViewModels;

public sealed partial class ProcessDataGridListViewModel : GenericDataGridViewModel<ProcessModel, ProcessEntity>
{
    public override string ViewName { get; protected set; } = Resources.Processes;

    public ProcessDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<ProcessModel, ProcessEntity> adapter)
       : base(commonServices, adapter)
    {
        CanNavigateToGrid = false;
        CanNavigateToCharting = false;
    }
}