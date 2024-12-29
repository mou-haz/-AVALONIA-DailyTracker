using DailyTracker.Application.Notifications.Models.NotificationModel;
using DailyTracker.Application.Notifications.ViewModel.DetailsViewModel;
using DailyTracker.Domain.Entities.NotificationEntities;

namespace DailyTracker.Views;

public sealed partial class NotificationView : DetailsPageWithAuxillarySupport<NotificationModel, NotificationEntity>
{
    public NotificationView()
    {
        InitializeComponent();
    }

}