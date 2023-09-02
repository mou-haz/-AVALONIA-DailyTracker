namespace DailyTracker.Application.DomainOperations;

internal sealed record GetCountQuery<TEntity, TSelect>(IQueryable<TSelect> Queryable) : QueryBase<int> where TEntity : class, IBaseEntity;