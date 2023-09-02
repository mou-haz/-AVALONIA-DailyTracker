namespace DailyTracker.Application.DomainOperations;

internal sealed record GetEntitiesStreamQuery<TEntity>(BaseRequestConfig<TEntity> RequestConfig) : IStreamRequest<TEntity> where TEntity : class, IBaseEntity;