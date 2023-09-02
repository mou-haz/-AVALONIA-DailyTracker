namespace DailyTracker.Application.DomainOperations;

internal sealed record DeleteEntitiesCommand<TEntity>(IEnumerable<TEntity> Entities) : CommandBase;