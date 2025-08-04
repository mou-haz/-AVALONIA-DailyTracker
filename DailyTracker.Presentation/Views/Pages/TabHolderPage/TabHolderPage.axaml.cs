using DailyTracker.Application.Common.CommonViewModels.GenericTabViewModel;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;
using DailyTracker.Base.Application.Extensions.Commands;

namespace DailyTracker.Views;

public abstract partial class TabHolderPage : UserControl, IPageWithViewModel<TabHolderBaseViewModel>
{
    public TabHolderPage()
    {
        InitializeComponent();
        //DataContext = Ioc.Default.GetService<MainTabsHolderViewModel>();
    }

    public TabHolderBaseViewModel PageViewModelImpl => DataContext as TabHolderBaseViewModel;

    public Task SetViewModelImpl(TabHolderBaseViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    private async void MainFrameLoaded(object? sender, RoutedEventArgs e)
    {
        Debug.WriteLine("main Frame Loaded");

        if (sender is IDataContextProvider { DataContext: BaseTabViewModel vm })
        {
            await vm.InitializeNavigationCommand.TryExecuteAsync(sender);
        }
    }
}