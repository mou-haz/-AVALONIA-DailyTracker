using CommunityToolkit.Mvvm.DependencyInjection;

namespace DailyTracker.Application.ViewModels;

public partial class MainTabsHolderViewModel : TabHolderBaseViewModel
{
    public MainTabsHolderViewModel(
        IDispatcherService dispatcherService,
        IMessenger messenger)
        : base(dispatcherService, messenger)
    {
    }

    protected override Func<BaseTabViewModel> newTabGetterFunc => () => Ioc.Default.GetService<MainTabViewModel>();
}
