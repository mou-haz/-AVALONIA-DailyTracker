namespace DailyTracker.Application.DomainOperations;

internal sealed record GetQueryableEntitiesAsQuery<TEntity,TReturn>(SelectorRequestConfig<TEntity, TReturn> RequestConfig,bool Distinct) : QueryBase<IQueryable<TReturn>> where TEntity : class, IBaseEntity;