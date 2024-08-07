using DailyTracker.Application.Notifications.ViewModel.NotificationDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationView : Page, IPageWithViewModel<NotificationDetailsViewModel>
{
    public NotificationView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NotificationDetailsViewModel ViewModel
    {
        get => (NotificationDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationDetailsViewModel), typeof(NotificationView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public Task SetViewModelImpl(NotificationDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public NotificationDetailsViewModel PageViewModelImpl => ViewModel;
}
