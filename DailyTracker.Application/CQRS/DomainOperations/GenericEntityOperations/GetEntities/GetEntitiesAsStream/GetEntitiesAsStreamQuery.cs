namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntitiesAsStreamQuery<TEntity,TReturn>(SelectorRequestConfig<TEntity, TReturn> RequestConfig,bool Distinct) : IStreamRequest<TReturn> 
    where TEntity : class, IBaseEntity;