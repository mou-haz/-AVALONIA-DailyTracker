namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericModelHomeViewModel<TModel, TEntity> : ViewModelBase, IPageViewModel,
    ISupportMessageUnitCommunication<BaseTabViewModel>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    public abstract string ViewName { get; }
    public abstract IconSource Icon { get; }
    public object NavigationArgs => CreateArgs();
    
    int ISupportMessageUnitCommunication<BaseTabViewModel>._commonMessageChannelId { get; set; } = 0;

    public GenericModelHomeViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
        Load();
    }

    [ObservableProperty]
    private string title;

    public abstract IEnumerable<NavigationItem> NavigationItems { get; }

    protected void TriggerNavigation(Type destinationType, object arg = null, object ldNavigationItem = null)
    {
        Messenger.Send(new TriggerNavigationMessage(destinationType, arg, ldNavigationItem),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    [RelayCommand]
    private void OnNavigationItemClick(NavigationItem item)
    {
        TriggerNavigation(item.ViewModel, item.NavigationParameter, item);
    }
}