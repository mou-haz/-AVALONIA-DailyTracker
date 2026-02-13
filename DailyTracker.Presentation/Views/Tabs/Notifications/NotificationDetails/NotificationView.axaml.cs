using DailyTracker.Domain.Entities.Notifications;
using DailyTracker.MVVM.Notifications.Models;

namespace DailyTracker.Views;

public sealed partial class NotificationView : DetailsPageWithAuxillarySupport<NotificationModel, NotificationEntity>
{
    public NotificationView()
    {
        InitializeComponent();
    }
}