namespace DailyTracker.Application.DomainOperations;

internal sealed record GetShortcutChildrenStreamQuery<TReturn>(long ShortcutId,Expression<Func<ShortcutEntity,TReturn>> SelectorExpression) : IStreamRequest<TReturn>;
internal sealed record GetShortcutChildrenStreamQuery(long ShortcutId) : IStreamRequest<ShortcutEntity>;