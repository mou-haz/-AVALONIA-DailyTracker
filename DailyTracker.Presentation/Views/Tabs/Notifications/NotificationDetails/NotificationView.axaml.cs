using DailyTracker.Application.Notifications.Models.NotificationModels;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker.Views;

public sealed partial class NotificationView : DetailsPageWithAuxillarySupport<NotificationModel, NotificationEntity>
{
    public NotificationView()
    {
        InitializeComponent();
    }
}