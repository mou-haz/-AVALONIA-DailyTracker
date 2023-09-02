namespace DailyTracker.Application.ViewModels;

public sealed partial class ShortcutDetailsViewModel : GenericDetailsViewModel<ShortcutModel, ShortcutEntity>
{
    public override string ViewName => Resources.Shortcuts;

    public ShortcutDetailsViewModel(ICommonServices commonServices) : base(commonServices) { }

    [ObservableProperty]
    private ObservableCollection<ProcessModel> suggestedProcesses;

    [ObservableProperty]
    private ObservableCollection<ShortcutModel> suggestedShortcuts;

    protected async override Task<ShortcutEntity> GetEntityById(long Id, CancellationToken cancellationToken)
    {
        return await _mediator.CreateStream(
            new GetEntitiesStreamQuery<ShortcutEntity>(
                new BaseRequestConfig<ShortcutEntity>(
                    Where: _ => _.Id == Id,
                    Take: 1,
                    AdditionalConfig: new ShortcutAdditionalConfig(IncludeAccess:true))),
                cancellationToken)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async override Task CancelItemSelection()
    {
        await base.CancelItemSelection().ConfigureAwait(false);

        foreach (var shortcut in Item.Shortcuts)
        {
            shortcut.UpdateId();
        }
    }

    protected override void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(ShortcutModel.ProcessId):
                SelectPropertyCommand.TryExecute();
                goto default;
            default:
                base.OnSelectedValueChanged(sender, e);
                break;
        }
    }

    private async Task UpdateSuggestedProcesses(CancellationToken cancellationToken)
    {
        var _newProcesses = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<ProcessEntity, ProcessModel>(
                new SelectorRequestConfig<ProcessEntity, ProcessModel>(Select: _ => new ProcessModel(_)), false), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => SuggestedProcesses = new(_newProcesses))
            .ConfigureAwait(false);
    }

    private async Task UpdateSuggestedShortcuts(CancellationToken cancellationToken)
    {
        var _newShortcuts = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<ShortcutEntity, ShortcutModel>(
                new SelectorRequestConfig<ShortcutEntity, ShortcutModel>(Select: _ => new ShortcutModel(_)), false),
                cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => SuggestedShortcuts = new(_newShortcuts))
            .ConfigureAwait(false);
    }

    protected async override Task RefreshSuggested(CancellationToken cancellationToken)
    {
        await Task.WhenAll(
            base.RefreshSuggested(cancellationToken),
            UpdateSuggestedProcesses(cancellationToken),
            UpdateSuggestedShortcuts(cancellationToken)).ConfigureAwait(false);
    }
}