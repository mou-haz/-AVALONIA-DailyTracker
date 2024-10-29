using DailyTracker.Application.Notifications.Monitors.Helpers;
using DailyTracker.Application.Notifications.Monitors.NotificationsMonitor;
using DailyTracker.Base.Domain.Common.ExpressionsHelpers;
using DailyTracker.Domain.Entities.NotificationEntity;

namespace DailyTracker.Presentation.Utilities.Decoys;

sealed class DecoyNotificationsMonitor : INotificationsMonitor
{
    public MonitorData UpcomingNotificationsData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

    public MonitorData RequiredNotificationsData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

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