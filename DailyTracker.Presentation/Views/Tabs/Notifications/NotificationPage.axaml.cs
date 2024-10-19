using DailyTracker.Application.Notifications.ViewModel.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationPage : UserControl, IPageWithViewModel<NotificationViewModel>
{
    public NotificationPage()
    {
        InitializeComponent();
    }

    public NotificationViewModel PageViewModelImpl => DataContext as NotificationViewModel;

    public Task SetViewModelImpl(NotificationViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}