namespace DailyTracker.Application.ViewModels;

public sealed partial class AppLogDetailsViewModel : GenericDetailsViewModel<ApplogModel, ApplogEntity>
{
    public override string ViewName => Resources.Logs;

    public AppLogDetailsViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }
}