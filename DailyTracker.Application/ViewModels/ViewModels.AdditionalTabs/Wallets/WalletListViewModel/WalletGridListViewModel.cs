namespace DailyTracker.Application.ViewModels;

public sealed partial class WalletGridListViewModel : GenericListViewModel<WalletModel, WalletEntity>
{
    public override string ViewName { get; protected set; } = Resources.Wallets;

    public WalletGridListViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }
}
