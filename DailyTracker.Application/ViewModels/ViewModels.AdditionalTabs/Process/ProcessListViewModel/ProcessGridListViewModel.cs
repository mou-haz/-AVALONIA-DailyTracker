namespace DailyTracker.Application.ViewModels;

public sealed partial class ProcessGridListViewModel : GenericListViewModel<ProcessModel, ProcessEntity>
{
    public override string ViewName { get; protected set; } = Resources.Processes;

    public ProcessGridListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
        CanNavigateToGrid = false;
        CanNavigateToCharting = false;
    }
}
