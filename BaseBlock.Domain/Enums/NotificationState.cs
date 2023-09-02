namespace DailyTracker.Base.Domain.Enums;

public sealed class NotificationState : SmartEnum<NotificationState>
{
    public static readonly NotificationState Warning = new("تحذير", 0);
    public static readonly NotificationState Alert = new("تنبيه", 1);
    public static readonly NotificationState Good = new("حالة جيدة", 2);
    public static readonly NotificationState WarningAndAlert = new("تنبيه و تحذير", 3);

    public NotificationState(string name, int value) : base(name, value)
    {
    }
}
