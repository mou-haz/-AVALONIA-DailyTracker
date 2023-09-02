namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntityByIdQuery<TEntity>(long EntityId) : QueryBase<TEntity>;