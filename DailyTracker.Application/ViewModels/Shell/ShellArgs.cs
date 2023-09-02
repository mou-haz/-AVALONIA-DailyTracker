namespace DailyTracker.Application.ViewModels;

public sealed record ShellArgs(Type ViewModel, object Parameter)
{
    public static ShellArgs CreateDefault() => new(typeof(DashboardViewModel), null);
}
