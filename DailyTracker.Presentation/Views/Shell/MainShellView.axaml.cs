using DailyTracker.Application.ViewHolders.Shell.MainShellViewModel;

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

    public MainShellViewModel PageViewModelImpl => DataContext as MainShellViewModel;

}