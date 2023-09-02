namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntityByKeyQuery<TEntity>(BaseRequestConfig<TEntity> RequestConfig) : QueryBase<TEntity>;