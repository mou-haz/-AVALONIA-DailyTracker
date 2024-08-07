using DailyTracker.Application.Notifications.ViewModel.NotificationListViewModel;

namespace DailyTracker.Views;

public sealed partial class NotificationDataGridList : UserControl
{
    public NotificationDataGridList()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public NotificationDataGridListViewModel ViewModel
    {
        get => (NotificationDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }
    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register("ViewModel", typeof(NotificationDataGridListViewModel), typeof(NotificationDataGridList), new PropertyMetadata(null));
    #endregion

}
