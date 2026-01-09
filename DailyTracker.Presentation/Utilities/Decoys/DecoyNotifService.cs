using DailyTracker.Base.Application.Services.Notification.BadgeNotifications;
using DailyTracker.Base.Application.Services.Notification.PushNotifications;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class DecoyNotifService : INotificationService
{
    public void UpdateRoot(object root)
    {

    }

    public ValueTask ShowActionAsync(ActionNotification actionNotification)
    {
        return ValueTask.CompletedTask;
    }

    public ValueTask ShowPushNotificationAsync(PushNotification pushNotification)
    {
        return ValueTask.CompletedTask;
    }

    public ValueTask ShowBadgeNotification(BadgeNotification notification) => ValueTask.CompletedTask;
}