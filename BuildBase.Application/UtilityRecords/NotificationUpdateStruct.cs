namespace DailyTracker.Base.Application.Messages;

public sealed record NotificationUpdateStruct(NotificationState State, int Required);
