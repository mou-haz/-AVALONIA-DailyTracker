namespace DailyTracker.Application.DomainOperations;

internal sealed record MarkNotificationAsDoneCommand(IEnumerable<long> NotificationIds) : CommandBase;