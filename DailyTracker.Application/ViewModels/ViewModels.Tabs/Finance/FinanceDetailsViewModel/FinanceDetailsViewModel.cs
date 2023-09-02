namespace DailyTracker.Application.ViewModels;

public sealed partial class FinanceDetailsViewModel : GenericDetailsViewModel<FinanceModel, FinanceEntity>,
    IRecipient<EntitiesAddMessage<WalletEntity>>,
    IRecipient<EntitiesDeletedMessage<WalletEntity>>,
    IRecipient<EntitiesUpdateMessage<WalletEntity>>
{
    public override string ViewName => Resources.Finances;

    public FinanceDetailsViewModel(ICommonServices commonServices) : base(commonServices) {  }

    public async void Receive(EntitiesUpdateMessage<WalletEntity> message)
    {
        await UpdateSuggestedWallets(default).ConfigureAwait(false);
    }

    public async void Receive(EntitiesDeletedMessage<WalletEntity> message)
    {
        await UpdateSuggestedWallets(default).ConfigureAwait(false);
    }

    public async void Receive(EntitiesAddMessage<WalletEntity> message)
    {
        await UpdateSuggestedWallets(default).ConfigureAwait(false);
    }

    protected async override Task RefreshSuggested(CancellationToken cancellationToken)
    {
        await UpdateSuggestedWallets(cancellationToken).ConfigureAwait(false);
    }

    #region Filler
    protected override void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(FinanceModel.Relatedentity):
                if (!EditableItem.NotTransferOperation)
                {
                    SelectPropertyCommand.TryExecute();
                    goto default;
                }
                else
                {
                    goto default;
                }
            case nameof(FinanceModel.Type):
            case nameof(FinanceModel.WalletId):
                SelectPropertyCommand.TryExecute();
                goto default;
            default:
                base.OnSelectedValueChanged(sender, e);
                break;
        }
    }
    #endregion

    #region SuggestedLists
    [ObservableProperty]
    private List<WalletModel> suggestedWallets;

    async Task UpdateSuggestedWallets(CancellationToken cancellationToken)
    {
        var _newWallets = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<WalletEntity, WalletModel>(
                new SelectorRequestConfig<WalletEntity, WalletModel>(Select: _ => new WalletModel(_)), false), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => SuggestedWallets = new(_newWallets))
            .ConfigureAwait(false);
    }

    protected async override Task<IEnumerable<string>> GetSuggested(string propertyName, string propertyCurrentValue)
    {
        return propertyName switch
        {
            var e when e == nameof(FinanceEntity.Notes) =>
            (await _mediator.CreateStream(new GetEntitiesAsStreamQuery<FinanceEntity, string[]>(
                new SelectorRequestConfig<FinanceEntity, string[]>(
                    Where: _ => _.Notes.ToLower().Contains(propertyCurrentValue.ToLower()),
                    Select: _ => _.Notes.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries)),
                false))
            .ToListAsync()
            .ConfigureAwait(false))
            .SelectMany(_ => _)
            .Distinct(),

            _ => await base.GetSuggested(propertyName, propertyCurrentValue).ConfigureAwait(false)
        };
    }
    #endregion
}