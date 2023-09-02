namespace DailyTracker.Base.Domain.Enums;

public sealed class NotificationFrequency : SmartEnum<NotificationFrequency>
{
    public static readonly NotificationFrequency Yearly = new("سنوي", 0);
    public static readonly NotificationFrequency Monthly = new("شهري", 1);
    public static readonly NotificationFrequency Weekly = new("أسبوعي", 2);
    public static readonly NotificationFrequency Daily = new("يومي", 3);
    public static readonly NotificationFrequency Other = new("آخر", 4);

    public NotificationFrequency(string name, int value) : base(name, value)
    {
    }
}
