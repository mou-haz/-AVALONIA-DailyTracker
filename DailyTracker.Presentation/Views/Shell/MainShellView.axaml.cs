using DailyTracker.Base.Application.Navigation;
using DailyTracker.MVVM.ViewHolders.Shell.MainShellViewModel;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class MainShellView : UserControl, IPageWithViewModel<MainShellViewModel>
{
    public MainShellView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(MainShellViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        viewModel.InitializeNavigationService(rootFrame);
        viewModel.InitializeNotificationService(notifControl);
        DataContext = viewModel;

        return Task.CompletedTask;
    }

    public MainShellViewModel? PageViewModelImpl => DataContext as MainShellViewModel;

    private void OnNavigationItemSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (PageViewModelImpl is not null && tabsSearchBox.SelectedItem is INavigationItem navItem)
        {
            PageViewModelImpl.SelectedItem = navItem;
        }
    }
}