namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntitiesCountQuery<TEntity>(BaseRequestConfig<TEntity> RequestConfig) : QueryBase<int> where TEntity : class, IBaseEntity;