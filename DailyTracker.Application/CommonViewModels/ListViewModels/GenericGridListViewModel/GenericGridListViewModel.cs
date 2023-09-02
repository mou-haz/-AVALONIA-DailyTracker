using System.Collections;

namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericListViewModel<TModel, TEntity> : CommonListViewModel<TModel, TEntity>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    public GenericListViewModel(ICommonServices commonServices)
        : base(commonServices) { }

    public override IEnumerable Items
    {
        get;
        protected set;
    }

    protected ModelItemsSource<TModel, TEntity> ItemsAdapter;

    protected async override Task RefreshImpl(CancellationToken cancellationToken = default)
    {
        ItemsAdapter ??= GetItemsSource();

        await DispatcherService.InvokeAsync(async () =>
        {
            ItemsCount = await ItemsAdapter.GetTotalCount(cancellationToken).ConfigureAwait(false);

            //if (Items is null)
            //{
            //    Items = new IncrementalLoadingCollection<ModelItemsSource<TModel, TEntity>, TModel>(
            //    source: ItemsAdapter,
            //    itemsPerPage: 15,
            //    onEndLoading: () =>
            //    {
            //        OnPropertyChanged(nameof(CurrentItemsCount));
            //        OnPropertyChanged(nameof(Title));
            //    },
            //    onError: _ => Debug.WriteLine($"IncrementalLoading<{typeof(TModel).Name}> Error :: {_.GetExceptionDescription()}"));

            //    OnPropertyChanged(nameof(Items));
            //}

            //if (Items is IncrementalLoadingCollection<ModelItemsSource<TModel, TEntity>, TModel> _incrementalLoadingSource)
            //{
            //    await _incrementalLoadingSource.RefreshAsync().ConfigureAwait(false);
            //}

        }).ConfigureAwait(false);
    }

    protected virtual ModelItemsSource<TModel, TEntity> GetItemsSource() => new(_mediator);

    protected override void OnNavigateToDataGrid()
    {
        Messenger.Send(new TriggerNavigationMessage(typeof(GenericDataGridViewModel<TModel, TEntity>), null, null),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    protected override void OnNavigateToGrid() {}/*=> throw new NotImplementedException("NavigateToGrid should not be called in GenericListViewModel<TModel,TEntity>");*/

    protected async override Task OnSubmitFilter(CancellationToken cancellationToken)
    {
        ItemsAdapter.UpdateFilter(ListFilterImpl.GetCurrentFilter());
        await OnRefresh(cancellationToken).ConfigureAwait(false);
    }
}