namespace DailyTracker.Application.DomainOperations;

internal sealed record GetSumQuery<TEntity>(Func<Task<IQueryable<double>>> QueryableSource) : QueryBase<double> where TEntity : class, IBaseEntity;
