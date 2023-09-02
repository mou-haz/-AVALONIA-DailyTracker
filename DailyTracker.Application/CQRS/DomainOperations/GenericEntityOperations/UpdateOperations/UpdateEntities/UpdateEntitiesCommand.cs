namespace DailyTracker.Application.DomainOperations;

internal sealed record UpdateEntitiesCommand<TEntity>(params TEntity[] Entities) : CommandBase;