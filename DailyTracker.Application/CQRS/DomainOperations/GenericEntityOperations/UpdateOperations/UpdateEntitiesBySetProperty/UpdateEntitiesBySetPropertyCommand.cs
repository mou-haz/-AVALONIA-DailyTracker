using DailyTracker.Domain.Repositories;

namespace DailyTracker.Application.DomainOperations;

internal sealed record UpdateEntitiesBySetPropertyCommand<TEntity>(BaseRequestConfig<TEntity> RequestConfig, PropertyCallExpressions<TEntity> PropertyCalls) : CommandBase where TEntity : class, IBaseEntity;