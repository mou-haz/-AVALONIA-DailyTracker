namespace DailyTracker.Base.Application.ViewModels;

public interface ILogService
{
    Task LogAsync(LogType type, string source, string action, string message, string description, CancellationToken cancellationToken = default);
    Task LogErrorAsync(string source, string action, Exception ex, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(CancellationToken cancellationToken = default);
}
