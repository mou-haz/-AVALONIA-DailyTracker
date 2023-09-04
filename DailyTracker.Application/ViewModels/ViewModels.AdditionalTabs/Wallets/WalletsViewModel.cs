namespace DailyTracker.Application.ViewModels;

public sealed partial class WalletViewModel : GenericModelHomeViewModel<WalletModel, WalletEntity>
{
    public override string ViewName => Resources.Wallets;
    public override IconSource Icon => new (new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\wallet_icons\wallet.png"));

    public WalletViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }
    
    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(WalletDataGridListViewModel), "قائمة المحافظ") { IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(WalletDetailsViewModel), "إضافة محفظة جديدة") {IconSource = new(0xE71D) };
        }
    }
}
