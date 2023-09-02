namespace DailyTracker.Application.DomainOperations;

internal sealed record WriteShortcutAccessCommand(long ShortcutId) : CommandBase;