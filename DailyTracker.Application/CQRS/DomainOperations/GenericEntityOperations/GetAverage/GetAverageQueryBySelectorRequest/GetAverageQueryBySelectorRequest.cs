namespace DailyTracker.Application.DomainOperations;

internal sealed record GetAverageQueryBySelectorRequest<TEntity>(SelectorRequestConfig<TEntity,double> RequestConfig) : QueryBase<double> where TEntity : class, IBaseEntity;
