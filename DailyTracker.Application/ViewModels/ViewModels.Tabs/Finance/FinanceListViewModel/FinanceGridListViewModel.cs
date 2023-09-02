namespace DailyTracker.Application.ViewModels;

public sealed partial class FinanceGridListViewModel : GenericListViewModel<FinanceModel, FinanceEntity>,
    IRecipient<EntitiesDeletedMessage<WalletEntity>>,
    IRecipient<EntitiesUpdateMessage<WalletEntity>>,
    IRecipient<EntitiesAddMessage<WalletEntity>>
{
    public override string ViewName { get; protected set; } = Resources.Finances;

    public FinanceGridListViewModel(ICommonServices commonServices)
        : base(commonServices) { }

    protected override ModelItemsSource<FinanceModel, FinanceEntity> GetItemsSource() => new FinanceModelsItemsSource(_mediator);

    [ObservableProperty]
    private List<WalletModel> walletSuggested;

    async Task LoadWalletSuggested(CancellationToken cancellationToken = default)
    {
        var updatedWallets = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<WalletEntity, WalletModel>(
                    new SelectorRequestConfig<WalletEntity, WalletModel>(
                        Select: _ => new WalletModel(_)),
                    false), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => WalletSuggested = updatedWallets).
            ConfigureAwait(false);
    }

    protected async override Task OnRefresh(CancellationToken token = default)
    {
        await LoadWalletSuggested(token).ConfigureAwait(false);
        await base.OnRefresh(token).ConfigureAwait(false);
    }

    public async void Receive(EntitiesDeletedMessage<WalletEntity> message)
    {
        await LoadWalletSuggested().ConfigureAwait(false);
    }
    public async void Receive(EntitiesUpdateMessage<WalletEntity> message)
    {
        await LoadWalletSuggested().ConfigureAwait(false);
    }
    public async void Receive(EntitiesAddMessage<WalletEntity> message)
    {
        await LoadWalletSuggested().ConfigureAwait(false);
    }
}
