namespace DailyTracker.Application.DomainOperations;

internal sealed record DeleteEntityCommand<TEntity>(TEntity Entity) : CommandBase;