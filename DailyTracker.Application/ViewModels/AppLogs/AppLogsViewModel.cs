namespace DailyTracker.Application.ViewModels;

public sealed partial class AppLogsViewModel : GenericDataGridViewModel<ApplogModel, ApplogEntity>
{
    public override string ViewName { get; protected set; } = Resources.Logs;

    public AppLogsViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<ApplogModel, ApplogEntity> adapter)
       : base(commonServices, adapter)
    {
        CanNavigateToCharting = false;
        CanNavigateToGrid = false;
        CanNavigateToItem = false;
    }

    public override void Load()
    {
        base.Load();

        Messenger.Unregister<EntitiesAddMessage<ApplogEntity>>(this);
        Messenger.Unregister<EntitiesUpdateMessage<ApplogEntity>>(this);
        Messenger.Unregister<EntitiesDeletedMessage<ApplogEntity>>(this);
    }
}