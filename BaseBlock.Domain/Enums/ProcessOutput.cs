namespace DailyTracker.Base.Domain.Enums;

public sealed class ProcessOutput : SmartEnum<ProcessOutput>
{
    public static readonly ProcessOutput NoWindow = new("إخفاء النافذة", 0);
    public static readonly ProcessOutput Window = new("إظهار النافذة", 1);

    public ProcessOutput(string name, int value)
        : base(name, value)
    {
    }
}
