using DailyTracker.Base.Application.Services.NotificationService;
using static DailyTracker.Controls.NotificationControl;

namespace DailyTracker.Controls;

internal sealed class LIFO_NM(NotificationControl notificationControl) : BaseNotificationManager(notificationControl)
{
    public override bool IsNotificationRunning => _currentNotification is not null && _currentNotification == _stackedNotifications.Last?.Value;
    protected override ActionNotification GetNextNotification() => _stackedNotifications.Last.Value;

    protected override void AddNotification(ActionNotification notification)
    {
        _stackedNotifications.AddLast(notification);
    }
    
    protected override void RemoveNext()
    {
        _stackedNotifications.RemoveLast();
    }
}
