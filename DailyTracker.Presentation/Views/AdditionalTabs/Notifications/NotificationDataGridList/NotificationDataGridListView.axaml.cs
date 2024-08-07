using DailyTracker.Application.Notifications.ViewModel.NotificationListViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationDataGridListView : Page, IPageWithViewModel<NotificationDataGridListViewModel>
{
    public NotificationDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NotificationDataGridListViewModel ViewModel
    {
        get => (NotificationDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationDataGridListViewModel), typeof(NotificationDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(NotificationDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public NotificationDataGridListViewModel PageViewModelImpl => ViewModel;
}
