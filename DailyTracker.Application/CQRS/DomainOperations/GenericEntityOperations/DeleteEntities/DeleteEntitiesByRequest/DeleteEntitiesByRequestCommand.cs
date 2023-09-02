namespace DailyTracker.Application.DomainOperations;

internal sealed record DeleteEntitiesByRequestCommand<TEntity>(BaseRequestConfig<TEntity> RequestConfig,bool CascadeDelete) : CommandBase where TEntity : class, IBaseEntity;