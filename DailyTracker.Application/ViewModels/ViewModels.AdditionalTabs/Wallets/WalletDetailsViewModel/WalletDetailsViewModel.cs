namespace DailyTracker.Application.ViewModels;

public sealed partial class WalletDetailsViewModel : GenericDetailsViewModel<WalletModel,WalletEntity>
{
    public override string ViewName => Resources.Wallets;
    public WalletDetailsViewModel(ICommonServices commonServices) : base(commonServices)
    {
    }
}