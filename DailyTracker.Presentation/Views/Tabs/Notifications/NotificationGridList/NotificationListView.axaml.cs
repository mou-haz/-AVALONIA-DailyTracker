using DailyTracker.Application.Notifications.ViewModel.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class NotificationListView : UserControl, IPageWithViewModel<NotificationGridListViewModel>
{
    public NotificationListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(NotificationGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public NotificationGridListViewModel PageViewModelImpl => DataContext as NotificationGridListViewModel;
}
