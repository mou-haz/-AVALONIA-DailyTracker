using DailyTracker.Application.Notifications.ViewModel.NotificationListViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationListView : Page, IPageWithViewModel<NotificationGridListViewModel>
{
    public NotificationListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NotificationGridListViewModel ViewModel
    {
        get => (NotificationGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationGridListViewModel), typeof(NotificationListView), new PropertyMetadata(null));
    #endregion

    public object PageViewModel => ViewModel;

    public NotificationGridListViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(NotificationGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}