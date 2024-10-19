using DailyTracker.Application.Notifications.ViewModel.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class NotificationDataGridListView : UserControl, IPageWithViewModel<NotificationDataGridListViewModel>
{
    public NotificationDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(NotificationDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public NotificationDataGridListViewModel PageViewModelImpl => DataContext as NotificationDataGridListViewModel;
}
