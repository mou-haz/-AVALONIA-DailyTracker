using DailyTracker.Application.Notifications.ViewModel.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationView : UserControl, IPageWithViewModel<NotificationDetailsViewModel>
{
    public NotificationView()
    {
        InitializeComponent();
    }

    public NotificationDetailsViewModel PageViewModelImpl => DataContext as NotificationDetailsViewModel;

    public Task SetViewModelImpl(NotificationDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}