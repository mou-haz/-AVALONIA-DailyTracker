namespace DailyTracker.Application.DomainOperations;

internal sealed record UpdateEntityCommand<TEntity>(TEntity Entity) : CommandBase;