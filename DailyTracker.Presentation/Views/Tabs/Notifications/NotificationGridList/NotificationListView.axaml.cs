using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker.Views;

public sealed partial class NotificationListView : GridListPage<NotificationModel, NotificationEntity>
{
    public NotificationListView()
    {
        InitializeComponent();
    }
}