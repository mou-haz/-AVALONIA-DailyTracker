namespace DailyTracker.Base.Domain.Enums;

public sealed class NotificationRepeat : SmartEnum<NotificationRepeat>
{
    public static readonly NotificationRepeat Continous = new("دائم", 0);
    public static readonly NotificationRepeat Specified = new("محدد", 1);

    public NotificationRepeat(string name, int value) : base(name, value)
    {
    }
}
