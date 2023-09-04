namespace DailyTracker.Application.ViewModels;

public sealed partial class MainTabViewModel : BaseTabViewModel
{
    public MainTabViewModel(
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
                typeof(MainTabsHolderViewModel),//new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\todo_icons\todo.svg") } },
                "تبويب المهام",
                NavigationParameter: new NavigationItem(typeof(TodoViewModel), "تبويب المهام"))
                {
                    IconSource = new(new Uri($@"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\todo_icons\todo 01.png")),
                };

            yield return
                new NavigationItem(
                    typeof(MainTabsHolderViewModel),
                    //new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri($@"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\finances_icons\finances.svg") } },
                    "تبويب العمليات المالية",
                    NavigationParameter: new NavigationItem(typeof(FinanceViewModel), "تبويب العمليات المالية"))
                {
                    IconSource = new(new Uri($@"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\finances_icons\finances0.png")),
                };

            yield return
                new NavigationItem(
                    typeof(MainTabsHolderViewModel),
                    //new ImageIconSource() { ImageSource = new SvgImageSource() { UriSource = new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\notes_icons\notes.svg") } },
                    "تبويب الملاحظات",
                    NavigationParameter: new NavigationItem(typeof(NoteViewModel), "تبويب الملاحظات"))
                {
                    IconSource = new(new Uri($@"{AppDomain.CurrentDomain.BaseDirectory}\Assets\Tabs_icons\notes_icons\notes.png")),
                };
        }
    }
}