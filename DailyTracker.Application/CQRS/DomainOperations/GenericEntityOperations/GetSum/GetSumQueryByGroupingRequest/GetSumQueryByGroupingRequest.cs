namespace DailyTracker.Application.DomainOperations;

internal sealed record GetSumQueryByGroupingRequest<TEntity, G>(GroupingRequestConfig<TEntity, G, double> RequestConfig) : QueryBase<double> where TEntity : class, IBaseEntity;
