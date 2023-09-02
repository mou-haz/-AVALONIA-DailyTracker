using CommunityToolkit.Mvvm.DependencyInjection;

namespace DailyTracker.Application.ViewModels;

public partial class AuxTabsHolderViewModel : TabHolderBaseViewModel
{
    public AuxTabsHolderViewModel(
        IDispatcherService dispatcherService,
        IMessenger messenger)
        : base(dispatcherService, messenger)
    {
    }

    protected override Func<BaseTabViewModel> newTabGetterFunc => () => Ioc.Default.GetService<AuxTabViewModel>();
}