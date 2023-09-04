namespace DailyTracker.Application.ViewModels;

public sealed partial class AuxTabViewModel : BaseTabViewModel
{
    public AuxTabViewModel(
       IDispatcherService dispatcherService,
       IMessenger messenger,
       INavigationInstance navigationManager)
       : base(dispatcherService, messenger, navigationManager) { }

    public static IEnumerable<NavigationItem> NavigationViewItems
    {
        get
        {
            yield return
                new NavigationItem(
                typeof(AuxTabsHolderViewModel),//new BitmapIconSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\wallet_icons\wallet.svg") },
                "تبويب المحافظ",
                NavigationParameter: new NavigationItem(typeof(WalletViewModel), "تبويب المحافظ"))
                {
                    IconSource = new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\wallet_icons\wallet.png")),
                };

            yield return
                new NavigationItem(
                typeof(AuxTabsHolderViewModel),//new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\notification_icons\notification.svg") } },
                "تبويب الإشعارات",
                NavigationParameter: new NavigationItem(typeof(NotificationViewModel), "تبويب الإشعارات"))
                {
                    IconSource = new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\notification_icons\notification.png")),
                };

            yield return
                new NavigationItem(
                typeof(AuxTabsHolderViewModel),//new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\shortcut_icons\shortcut.svg") } },
                "تبويب الاختصارات",
                NavigationParameter: new NavigationItem(typeof(ShortcutViewModel), "تبويب الاختصارات"))
                {
                    IconSource = new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\shortcut_icons\shortcut.png")),
                };

            yield return
               new NavigationItem(
               typeof(AuxTabsHolderViewModel),//new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\process_icons\process.svg") } },
                "تبويب العمليات",
                NavigationParameter: new NavigationItem(typeof(ProcessViewModel), "تبويب العمليات"))
               {
                   IconSource = new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\process_icons\process.png")),
               };
        }
    }
}