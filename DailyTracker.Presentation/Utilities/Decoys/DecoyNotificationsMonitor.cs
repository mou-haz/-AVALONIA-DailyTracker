using DailyTracker.Application.Monitors;
using DailyTracker.Application.Monitors.Helpers;
using DailyTracker.Base.Domain.Common.ExpressionsHelpers;
using DailyTracker.Domain.Entities.Notifications;

namespace DailyTracker.Presentation.Utilities.Decoys;

sealed class DecoyNotificationsMonitor : INotificationsMonitor
{
    public MonitorData UpcomingNotificationsData { get; }
    public MonitorData RequiredNotificationsData { get; }

    public IAsyncEnumerable<T> GetRequiredNotificationsAs<T>(ExpressionFuncDecoy<NotificationEntity, T> selector,
        CancellationToken cancellationToken = default) => new NotificationEntity[]
        {
            new(),
            new(),
        }.Select<NotificationEntity, T>(selector)
        .ToAsyncEnumerable();

    public IAsyncEnumerable<T> GetUpcomingNotificationsAs<T>(ExpressionFuncDecoy<NotificationEntity, T> selector,
        CancellationToken cancellationToken = default) => new NotificationEntity[]
        {
            new(),
            new(),
        }.Select<NotificationEntity, T>(selector)
        .ToAsyncEnumerable();

    public ValueTask LoadAsync(bool force = false) => ValueTask.CompletedTask;
}