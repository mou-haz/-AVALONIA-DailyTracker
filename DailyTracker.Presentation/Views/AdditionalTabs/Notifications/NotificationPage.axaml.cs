using DailyTracker.Application.Notifications.ViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationPage : Page, IPageWithViewModel<NotificationViewModel>
{
    public NotificationPage()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NotificationViewModel ViewModel
    {
        get => (NotificationViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NotificationViewModel), typeof(NotificationPage), new PropertyMetadata(null));
    #endregion

    public NotificationViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(NotificationViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}