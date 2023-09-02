namespace DailyTracker.Application.DomainOperations;
internal sealed record GetDistinctEntityQuery<TEntity>(string PropertyName, object Value, TEntity Default = default) : QueryBase<TEntity>
    where TEntity : class, IBaseEntity;