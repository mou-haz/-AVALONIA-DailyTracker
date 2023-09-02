namespace DailyTracker.Application.DomainOperations;

internal sealed record GetSumQueryBySelectorRequest<TEntity>(SelectorRequestConfig<TEntity, double> RequestConfig) : QueryBase<double> where TEntity : class, IBaseEntity;
