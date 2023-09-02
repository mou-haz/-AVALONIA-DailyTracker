namespace DailyTracker.Application.ViewModels;

public sealed partial class FinanceDataGridListViewModel : GenericDataGridViewModel<FinanceModel, FinanceEntity>,
    IRecipient<EntitiesDeletedMessage<WalletEntity>>,
    IRecipient<EntitiesUpdateMessage<WalletEntity>>,
    IRecipient<EntitiesAddMessage<WalletEntity>>
{
    public override string ViewName { get; protected set; } = Resources.Finances;

    public FinanceDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<FinanceModel, FinanceEntity> adapter)
       : base(commonServices, adapter)
    {
    }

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

    //public ObservableCollection<WalletModel> WalletSuggested { get; }
    //  = new ObservableCollection<WalletModel>();

        //async Task LoadWalletSuggested(CancellationToken cancellationToken = default)
        //{
        //    WalletSuggested.Clear();

        //    var temp = _mediator.CreateStream(new GetEntitiesAsStreamQuery<WalletEntity, WalletModel>(
        //                new SelectorRequestConfig<WalletEntity, WalletModel>(
        //                    Select: _ => new WalletModel(_)),
        //                false));

        //    await foreach (var item in temp.ConfigureAwait(false))
        //    {
        //        WalletSuggested.Add(item);
        //    }
        //}

    protected async override Task RefreshImpl(CancellationToken token = default)
    {
        await base.RefreshImpl(token).ConfigureAwait(false);
        await LoadWalletSuggested(token).ConfigureAwait(false);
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