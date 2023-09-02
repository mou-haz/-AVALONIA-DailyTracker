namespace DailyTracker.Application.ViewModels;

public sealed record CommonGenericListArgs(bool IsEmpty, object Filter)
{
    public static CommonGenericListArgs CreateEmpty() => new(true, null);

    public CommonGenericListArgs() : this(default, default)
    {
    }
}
