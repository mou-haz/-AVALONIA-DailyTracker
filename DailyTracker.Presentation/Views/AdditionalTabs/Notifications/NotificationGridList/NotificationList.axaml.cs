using DailyTracker.Application.Notifications.ViewModel.NotificationListViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationList : UserControl
{
    public NotificationList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public NotificationGridListViewModel ViewModel
    {
        get => (NotificationGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(NotificationGridListViewModel), typeof(NotificationList), new PropertyMetadata(null));
    #endregion

}
