namespace DailyTracker.Application.ViewModels;

public sealed partial class WalletDataGridListViewModel : GenericDataGridViewModel<WalletModel, WalletEntity>
{
    public override string ViewName { get; protected set; } = Resources.Wallets;

    public WalletDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<WalletModel, WalletEntity> adapter)
       : base(commonServices, adapter)
    {
    }
}