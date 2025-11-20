using DailyTracker.Domain.Entities.Notifications;
using DailyTracker.MVVM.Notifications.Models.NotificationModels;

namespace DailyTracker.Views;

public sealed partial class NotificationView : DetailsPageWithAuxillarySupport<NotificationModel, NotificationEntity>
{
    public NotificationView()
    {
        InitializeComponent();
    }
}