namespace DailyTracker.Application.DomainOperations;

internal sealed record GetDistnitctEntityPropertyQuery<TEntity>(string PropertyName) : QueryBase<IEnumerable<object>> where TEntity : class, IBaseEntity; 
