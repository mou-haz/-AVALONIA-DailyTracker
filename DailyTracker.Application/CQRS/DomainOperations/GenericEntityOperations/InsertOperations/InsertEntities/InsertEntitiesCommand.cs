namespace DailyTracker.Application.DomainOperations;

internal sealed record InsertEntitiesCommand<TEntity>(IEnumerable<TEntity> Entities) : CommandBase;