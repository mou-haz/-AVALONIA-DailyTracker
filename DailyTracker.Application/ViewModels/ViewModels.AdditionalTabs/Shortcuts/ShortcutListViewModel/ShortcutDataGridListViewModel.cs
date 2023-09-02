namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutDataGridListViewModel : GenericDataGridViewModel<ShortcutModel, ShortcutEntity>,
    IRecipient<EntitiesDeletedMessage<ProcessEntity>>,
    IRecipient<EntitiesUpdateMessage<ProcessEntity>>,
    IRecipient<EntitiesAddMessage<ProcessEntity>>
{
    public override string ViewName { get; protected set; } = Resources.Shortcuts;

    public ShortcutDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<ShortcutModel, ShortcutEntity> adapter)
       : base(commonServices, adapter)
    {
        CanNavigateToGrid = false;
        CanNavigateToCharting = false;
    }
    
    [ObservableProperty]
    private List<ProcessModel> processSuggested;

    private async Task RefreshProcessSuggested(CancellationToken cancellationToken = default)
    {
        var updatedProcesses = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<ProcessEntity, ProcessModel>(
                     new SelectorRequestConfig<ProcessEntity, ProcessModel>(
                         Select: _ => new ProcessModel(_)),
                     false), cancellationToken)
             .ToListAsync(cancellationToken)
             .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => ProcessSuggested = updatedProcesses).
            ConfigureAwait(false);
    }

    protected async override Task RefreshImpl(CancellationToken cancellationToken = default)
    {
        await base.RefreshImpl(cancellationToken).ConfigureAwait(false);
        await RefreshProcessSuggested(cancellationToken).ConfigureAwait(false);
    }

    public async void Receive(EntitiesDeletedMessage<ProcessEntity> message)
    {
        await RefreshProcessSuggested().ConfigureAwait(false);
    }
    public async void Receive(EntitiesUpdateMessage<ProcessEntity> message)
    {
        await RefreshProcessSuggested().ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<ProcessEntity> message)
    {
        await RefreshProcessSuggested().ConfigureAwait(false);
    }
}