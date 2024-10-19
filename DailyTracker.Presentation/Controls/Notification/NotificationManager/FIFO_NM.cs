using DailyTracker.Base.Application.Services.NotificationService;
using static DailyTracker.Controls.NotificationControl;

namespace DailyTracker.Controls;

internal sealed class FIFO_NM(NotificationControl notificationControl) : BaseNotificationManager(notificationControl)
{
    public override bool IsNotificationRunning => _currentNotification is not null && _currentNotification == _stackedNotifications.First?.Value;
    protected override ActionNotification GetNextNotification() => _stackedNotifications.First.Value;

    protected override void AddNotification(ActionNotification notification)
    {
        _stackedNotifications.AddLast(notification);
    }

    protected override void RemoveNext()
    {
        _stackedNotifications.RemoveFirst();
    }
}