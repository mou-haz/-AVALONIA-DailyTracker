namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDetailsViewModel<TModel, TEntity> : BaseEntityDetailsViewModel,
    IRecipient<EntitiesDeletedMessage<TEntity>>,
    IRecipient<EntitiesUpdateMessage<TEntity>>,
    ISupportMessageUnitCommunication<BaseTabViewModel>,
    INavigatedTo
    where TEntity : class,IBaseEntity
    where TModel : BaseEntityViewWrapper<TEntity>, new()
{
    public abstract string ViewName { get; }

    int ISupportMessageUnitCommunication<BaseTabViewModel>._commonMessageChannelId { get; set; } = 0;

    public GenericDetailsViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
        Item = new();
    }

    protected async Task SilentUpdateValidationEditing()
    {
        await PausePropertyUpdates().ConfigureAwait(false);
        
        await DispatcherService.InvokeAsync(() => EditableItem.SetValidationEditing())
            .ConfigureAwait(false);
        
        await ResumePropertyUpdates().ConfigureAwait(false);
    }

    public GenericDetailsLoadArgs ViewModelArgs { get; private set; }

    public override GenericDetailsLoadArgs CreateArgs()
    {
        return new GenericDetailsLoadArgs
        {
            modelId = Item?.Id ?? 0
        };
    }

    public async override void Load()
    {
        base.Load();

        Messenger.Register<SelectedPropertyRequestMessage, int>(this, ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId, (o, m) => m.Reply(SelectedProperty));
        Messenger.Register<SelectedValueRequestMessage, int>(this, ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId, (o, m) => m.Reply(SelectedValue));

        Messenger.Register<DetailsViewModelTypeRequest, int>(this, ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId, (o, m) => m.Reply(GetType()));

        Messenger.Register<UpdateEditableItemValueMessage, int>(this, ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId, Receive);
        
        await SilentUpdateValidationEditing().ConfigureAwait(false);
    }

    protected void SendTabTitleMessage(string newTabTitle)
    {
        Messenger.Send(new TabTitleMessage(newTabTitle),
                ((ISupportMessageUnitCommunication<BaseTabViewModel>)this)._commonMessageChannelId);
    }

    public async override void Unload()
    {
        ViewModelArgs = null;
        await PausePropertyUpdates().ConfigureAwait(false);
        base.Unload();
    }

    public override BaseModel Entity => EditableItem;

    [ObservableProperty]
    private TModel _editableItem = null;
    
    public override bool IsValid => EditableItem != null && !EditableItem.HasErrors;

    public async Task LoadAsync(GenericDetailsLoadArgs detailsArgs, CancellationToken cancellationToken = default)
    {
        Load();

        await RefreshSuggested(cancellationToken).ConfigureAwait(false);

        if (detailsArgs is null)
        {
            return;
        }

        var _argItem = await GetToPopulateModelFromArgs(detailsArgs, default).ConfigureAwait(false);
        await DispatcherService.InvokeAsync(() =>
        {
            Item = _argItem;
            SendTabTitleMessage($"عرض بيانات {ViewName}");
        }).ConfigureAwait(false);
    }

    private async Task<TModel> GetToPopulateModelFromArgs(GenericDetailsLoadArgs args, CancellationToken cancellationToken)
    {
        var result = new TModel();
        if (args.IsNew)
        {
            return result;
        }

        var item = await GetEntityById(args.modelId.Value,cancellationToken).ConfigureAwait(false);
        if (item is null)
        {
            return new TModel { Id = args.modelId.Value };
        }

        await DispatcherService.InvokeAsync(() => IsItemSelected = true).ConfigureAwait(false);
        return result.UpdateSource(item) as TModel;
    }

    protected async virtual Task<TEntity> GetEntityById(long Id, CancellationToken cancellationToken)
    {
        return await _mediator.Send(new GetEntityByIdQuery<TEntity>(Id), cancellationToken)
                              .ConfigureAwait(false);
    }

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await RefreshSuggested(token).ConfigureAwait(false);
    }

    protected async virtual Task RefreshSuggested(CancellationToken cancellationToken)
    {
        await Task.CompletedTask;
    }

    public async Task PausePropertyUpdates()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            IgnorePropertyUpdates = true;
            EditableItem.PropertyChanged -= OnSelectedValueChanged;
        }).ConfigureAwait(false);
    }

    public async Task ResumePropertyUpdates()
    {
        await DispatcherService.InvokeAsync(() =>
        {
            EditableItem.PropertyChanged += OnSelectedValueChanged;
            IgnorePropertyUpdates = false;
        }).ConfigureAwait(false);
    }

    public Func<string, string, Task<IEnumerable<string>>> SuggestionSource => 
        (propName, propValue) => GetSuggested(propName, propValue);

    protected async virtual Task<IEnumerable<string>> GetSuggested(string propertyName,string propertyCurrentValue)
    {
        var _result = await _mediator.Send(
            new GetEntityDistnitctPropertyValuesQuery<TEntity>(
                propertyName, 
                propertyCurrentValue))
            .ConfigureAwait(false);

        return _result.Cast<string>();
    }

    public async Task OnNavigatedTo(object parameter)
    {
        await LoadAsync(parameter as GenericDetailsLoadArgs).ConfigureAwait(false);
    }
}
