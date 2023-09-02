namespace DailyTracker.Application.DomainOperations;

internal sealed record InsertEntityCommand<TEntity>(TEntity Entity) : QueryBase<long>;