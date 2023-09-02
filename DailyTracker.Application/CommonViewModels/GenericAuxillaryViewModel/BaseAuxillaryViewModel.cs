namespace DailyTracker.Application.ViewModels;

public record SimilarValueNodeRecord(string propertyName,object value);

public abstract partial class BaseAuxillaryViewModel : ViewModelBase
{
    protected BaseAuxillaryViewModel(ICommonServices commonServices, bool isActive = true) 
        : base(commonServices, isActive)
    {
    }

    public ObservableCollection<NodeStringDecoy> TreeNodes { get; protected set; }

    [RelayCommand(CanExecute = nameof(CanUpdateNodeChildren), IncludeCancelCommand = true)]
    protected abstract Task UpdateNodeChildren(NodeStringDecoy viewNode, CancellationToken token = default);

    protected abstract bool CanUpdateNodeChildren(NodeStringDecoy viewNode);
}

public abstract partial class GenericAuxillaryViewModel<TModel, TEntity> : BaseAuxillaryViewModel,
    IRecipient<EntitiesUpdateMessage<TEntity>>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseAuditableEntity
{
    public abstract string ViewName { get; protected set; }
    protected int UnitChannelId { get; init; }

    public GenericAuxillaryViewModel(ICommonServices commonServices, int unitChannelId = default)
        : base(commonServices)
        =>  UnitChannelId = unitChannelId;

    protected int RecentCount =>Convert.ToInt32(Messenger.Send(new SettignsRequestMessage<int>(nameof(RecentCount))).Response);

    [ObservableProperty]
    protected NodeStringDecoy recentNode = null;

    [ObservableProperty]
    protected NodeStringDecoy similarNode = null;

    [ObservableProperty]
    protected NodeStringDecoy previousNode = null;

    [ObservableProperty]
    protected NodeStringDecoy requiredNode = null;

}