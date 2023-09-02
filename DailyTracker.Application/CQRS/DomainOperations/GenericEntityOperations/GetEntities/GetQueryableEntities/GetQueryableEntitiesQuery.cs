namespace DailyTracker.Application.DomainOperations;

internal sealed record GetQueryableEntitiesQuery<TEntity>(BaseRequestConfig<TEntity> RequestConfig) : QueryBase<IQueryable<TEntity>> where TEntity : class, IBaseEntity;