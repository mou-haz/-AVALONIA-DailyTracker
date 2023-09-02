using System.Collections;

namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDataGridViewModel<TModel, TEntity> : CommonListViewModel<TModel, TEntity>
where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    private IInfiniteAsyncSourceAdapter<TModel,TEntity> ItemsAdapter { get; }

    public GenericDataGridViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<TModel, TEntity> _itemsAdapter)
        : base(commonServices)
    {
        ItemsAdapter = _itemsAdapter;
        ItemsAdapter.ItemsLoaded += (s, arg) =>
        {
            OnPropertyChanged(nameof(CurrentItemsCount));
            OnPropertyChanged(nameof(Title));
        };
    }

    public override IEnumerable Items 
    {
        get => ItemsAdapter.Items;
        protected set => throw new NotSupportedException("Can't set items of GenericDataGridViewModel");
    }
    //public override ObservableCollection<TModel> Items { get; protected set; }
    protected async override Task RefreshImpl(CancellationToken cancellationToken = default)
    {
        await DispatcherService.InvokeAsync(async () =>
        {
            ItemsCount = await ItemsAdapter.GetCountAsync(cancellationToken).ConfigureAwait(false);

            ItemsAdapter.RefreshRows();
            ItemsAdapter.UpdateSummaries();

            OnPropertyChanged(nameof(Items));
            OnPropertyChanged(nameof(Title));

        }).ConfigureAwait(false);
    }

    protected override void OnNavigateToGrid()
    {
        Messenger.Send(new TriggerNavigationMessage(typeof(GenericListViewModel<TModel, TEntity>), null, null),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    protected override void OnNavigateToDataGrid() => throw new NotImplementedException("OnNavigateToDataGrid should be called in GenericDataGridViewModel<TModel,TEntity>");

    protected async override Task OnSubmitFilter(CancellationToken cancellationToken)
    {
        ItemsAdapter.UpdateFilter(ListFilterImpl.GetCurrentFilter());
        await OnRefresh(cancellationToken).ConfigureAwait(false);
    }
}