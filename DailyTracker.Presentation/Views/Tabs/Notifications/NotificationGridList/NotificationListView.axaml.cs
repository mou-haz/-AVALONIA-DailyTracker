using DailyTracker.Domain.Entities.Notifications;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;

namespace DailyTracker.Views;

public sealed partial class NotificationListView : GridListPage<NotificationModel, NotificationEntity>
{
    public NotificationListView()
    {
        InitializeComponent();
    }
}