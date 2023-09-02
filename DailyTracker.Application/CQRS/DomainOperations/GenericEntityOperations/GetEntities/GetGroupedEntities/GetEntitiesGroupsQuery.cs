namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntitiesGroupsQuery<TEntity,TGroup>(GroupingRequestConfig<TEntity,TGroup,object> RequestConfig) : QueryBase<IDictionary<TGroup, IEnumerable<TEntity>>> where TEntity : class, IBaseEntity;