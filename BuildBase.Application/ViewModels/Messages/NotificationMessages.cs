namespace DailyTracker.Base.Application.Messages;

public sealed class NotificationSettingsUpdatedMessage
{
}

public sealed class NotificationUpdated 
{
    public NotificationUpdated(NotificationUpdateStruct notificationUpdateStruct) 
    {
        NotificationUpdateStruct = notificationUpdateStruct;
    }
    public NotificationUpdateStruct NotificationUpdateStruct { get;  }
}