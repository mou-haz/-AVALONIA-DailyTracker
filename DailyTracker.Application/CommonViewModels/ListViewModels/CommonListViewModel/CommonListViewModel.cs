namespace DailyTracker.Application.ViewModels;

public abstract partial class CommonListViewModel<TModel, TEntity> :
    ListViewModelBase,
    INavigatedTo,
    ISupportMessageUnitCommunication<BaseTabViewModel>,
    IRecipient<EntitiesAddMessage<TEntity>>,
    IRecipient<EntitiesUpdateMessage<TEntity>>,
    IRecipient<EntitiesDeletedMessage<TEntity>>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    int ISupportMessageUnitCommunication<BaseTabViewModel>._commonMessageChannelId { get; set; } = 0;

    public CommonListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
        ListFilterImpl = new DomainEntityFilter<TEntity>(_mediator);
        OnPropertyChanged(nameof(ListFilter));
    }

    protected override DomainEntityFilter<TEntity> ListFilterImpl { get; } = null;

    public override Func<string, Task<IEnumerable<object>>> GridDistinctForFieldGetter => _ => _mediator.Send(new GetDistnitctEntityPropertyQuery<TEntity>(_));

    protected virtual int CurrentItemsCount => Items?.OfType<object>().Count() ?? 0;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Title))]
    private int _itemsCount = 0;
    
    public override string Title => $"{CurrentItemsCount} / {ItemsCount}";

    public async Task LoadAsync(object args)
    {
        Load();

        ViewModelArgs = (args as CommonGenericListArgs) ?? new CommonGenericListArgs();
        Filter = ViewModelArgs.Filter;

        await RefreshCommand.TryExecuteAsync().ConfigureAwait(false);
    }

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await DecorateTask(RefreshImpl(token), $"{Resources.Refreshing} {ViewName}")
            .ConfigureAwait(false);
    }

    protected GenericDetailsLoadArgs GetDetailsArgsForNavigation(TModel item) => 
        item is not null ? new GenericDetailsLoadArgs()
        {
            modelId = item.Id
        } : null;

    public async Task OnNavigatedTo(object parameter)
    {
        await LoadAsync(parameter).ConfigureAwait(false);
    }

    #region Messages Receivers
    public async void Receive(EntitiesAddMessage<TEntity> message)
    {
        await RefreshCommand.TryExecuteAsync().ConfigureAwait(false);
    }
    public async void Receive(EntitiesUpdateMessage<TEntity> message)
    {
        await RefreshCommand.TryExecuteAsync().ConfigureAwait(false);
    }
    public async void Receive(EntitiesDeletedMessage<TEntity> message)
    {
        await RefreshCommand.TryExecuteAsync().ConfigureAwait(false);
    }
    #endregion

    #region NavigationCommand

    protected override void OnNavigateToItem(object _item)
    {
        Messenger.Send(new TriggerNavigationMessage(
            typeof(GenericDetailsViewModel<TModel, TEntity>),
            GetDetailsArgsForNavigation(_item as TModel),
            _item),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    protected async override Task OnOpenItemInNewWindow(object _item, CancellationToken cancellationToken = default)
    {
        if (_item is not TModel item)
        {
            return;
        }

        await _mediator.Send(new OpenInNewWindowCommand(typeof(GenericDetailsViewModel<TModel, TEntity>), GetDetailsArgsForNavigation(item)), cancellationToken)
            .ConfigureAwait(false);
    }

    protected override void OnOpenItemInNewTab(object _item)
    {
        if (_item is not TModel item)
        {
            return;
        }

        Messenger.Send(new AddTabMessage(
            typeof(GenericDetailsViewModel<TModel, TEntity>),
            "",
            item is not null ? new GenericDetailsLoadArgs()
            {
                modelId = item.Id
            } : null),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    protected override void OnNavigateToCharting()
    {
        Messenger.Send(
            new TriggerNavigationMessage(
                typeof(ChartFlyoutViewModelBase),
                typeof(GenericChartFlyoutViewModel<TModel, TEntity>),
                null),
            ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    #endregion

    #region EntitiesCommands
    protected async override Task OnDeleteSelection(IList<object> _selectedItems, CancellationToken token = default)
    {
        var selectedItems = _selectedItems?.Cast<TModel>();
        if (selectedItems is null || !selectedItems.Any())
        {
            return;
        }

        await DecorateTask(ExecuteItemsDeletion(selectedItems, token),
            $"{Resources.DeletingMsg} {selectedItems.Count()} عناصر",
            DeleteSelectionCancelCommand).ConfigureAwait(false);
    }

    private async Task ExecuteItemsDeletion(IEnumerable<TModel> selectedItems, CancellationToken token)
    {
        var ConfirmDelete = await _dialogService.ShowAsync(Resources.ConfirmDeleteTitle,
            Resources.ConfirmDeleteMsg,
            Resources.ConfirmPosResponse,
            Resources.ConfirmNegResponse).ConfigureAwait(false);

        if (!ConfirmDelete.Value)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        await _mediator.Send(
            new DeleteEntitiesCommand<TEntity>(
                selectedItems.Select(_ => _.GetBaseEntity())),
            token).ConfigureAwait(false);
    }

    #endregion
}