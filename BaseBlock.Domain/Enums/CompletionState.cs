namespace DailyTracker.Base.Domain.Enums;

public sealed class CompletionState : SmartEnum<CompletionState>
{
    public static readonly CompletionState CompletedDone = new("منتهي مكتمل", 0);
    public static readonly CompletionState CompletedNotDone = new("غير منتهي مكتمل", 1);
    public static readonly CompletionState NotCompletedDone = new("منتهي غير مكتمل", 2);
    public static readonly CompletionState NotCompletedNotDone = new("غير منتهي غير مكتمل", 3);

    public CompletionState(string name, int value) : base(name, value)
    {
    }
}
