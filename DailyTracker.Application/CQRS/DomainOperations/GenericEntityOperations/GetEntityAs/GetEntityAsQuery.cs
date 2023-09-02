namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntityAsQuery<TEntity,TResult>(SelectorRequestConfig<TEntity,TResult> RequestConfig) : QueryBase<TResult> where TEntity : class, IBaseEntity;