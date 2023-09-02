namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntityDistnitctPropertyValuesQuery<TEntity>(string PropertyName,string InclusionFilter) : QueryBase<IEnumerable<object>> where TEntity : class, IBaseEntity;