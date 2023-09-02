namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntitiesGroupedAsStreamQuery<TEntity, TGroup, TReturn>(GroupingRequestConfig<TEntity, TGroup, TReturn> RequestConfig) : IStreamRequest<TReturn> where TEntity : class, IBaseEntity;
