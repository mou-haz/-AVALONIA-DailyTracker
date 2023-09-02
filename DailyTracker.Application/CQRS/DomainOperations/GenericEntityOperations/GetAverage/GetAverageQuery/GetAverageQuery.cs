namespace DailyTracker.Application.DomainOperations;

internal sealed record GetAverageQuery<TEntity>(Func<Task<IQueryable<double>>> QueryableSource) : QueryBase<double> where TEntity : class, IBaseEntity;
