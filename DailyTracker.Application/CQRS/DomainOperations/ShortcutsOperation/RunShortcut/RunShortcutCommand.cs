namespace DailyTracker.Application.DomainOperations;

internal sealed record RunShortcutCommand(long ShortcutId) : CommandBase;