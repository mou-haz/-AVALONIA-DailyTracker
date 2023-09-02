using System.Linq.Expressions;

namespace DailyTracker.Domain.Repository;

public interface IEntityRepository<TEntity> : IBaseEntityRepository where TEntity : class, IBaseEntity
{
    Task<IEnumerable<TResult>> QueryAsync<TResult>(string Sql, object param = null, IDbTransaction transaction = null);
    Task Execute(string Sql, object param = null, IDbTransaction transaction = null);

    IQueryable<TEntity> GetAll(BaseRequestConfig<TEntity> requestConfig = null);
    IAsyncEnumerable<TEntity> GetAllAsEnumerable(BaseRequestConfig<TEntity> queryRequest);
    Task<IDictionary<TGroup, IEnumerable<TEntity>>> GetAllGrouped<TGroup>(GroupingRequestConfig<TEntity, TGroup, object> queryRequest, CancellationToken cancellationToken = default);
    IQueryable<T> GetAllGroupedAs<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest);
    Task<IDictionary<G, IEnumerable<T>>> GetAllGroupedAsDictionary<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest, CancellationToken cancellationToken);
    IQueryable<TReturn> GetAs<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, bool Distinict = true);
    IAsyncEnumerable<TReturn> GetAsEnumerableAsync<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, bool Distinict = true);

    Task<int> GetCount(BaseRequestConfig<TEntity> queryRequest, CancellationToken cancellationToken = default);
    Task<TEntity> GetSingleById(long Id, CancellationToken cancellationToken = default);
    Task<TEntity> GetSingleByKey(BaseRequestConfig<TEntity> queryRequest, CancellationToken cancellationToken = default);
    Task<TReturn> GetSingleAs<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, CancellationToken cancellationToken = default);

    Task Insert(IEnumerable<TEntity> models, CancellationToken cancellationToken = default);
    Task<long> Insert(TEntity model, CancellationToken cancellationToken = default);

    Task Update(BaseRequestConfig<TEntity> baseRequestConfig, PropertyCallExpressions<TEntity> PropertyCalls, CancellationToken cancellationToken = default);
    Task Update(IEnumerable<TEntity> models, CancellationToken cancellationToken = default);
    Task Update(TEntity newModel, CancellationToken cancellationToken = default);

    Task Delete(BaseRequestConfig<TEntity> requestConfig, bool CascadeDelete = false, CancellationToken cancellationToken = default);
    Task Delete(IEnumerable<TEntity> models, bool CascadeDelete = false, CancellationToken cancellationToken = default);
    Task Delete(TEntity model, bool CascadeDelete = false, CancellationToken cancellationToken = default);

    Task SyncWithModels(IEnumerable<TEntity> toPersistEntities, Expression<Func<TEntity, bool>> currentEntitiesFilter = null, SyncMode mode = SyncMode.Upsert, CancellationToken cancellationToken = default);

    Task<int> GetCountAsync<T>(IQueryable<T> queryable, CancellationToken cancellationToken = default);
    Task<double> GetSumAsync(Func<Task<IQueryable<double>>> queryableSource, CancellationToken cancellationToken = default);
    Task<double> GetAverageAsync(Func<Task<IQueryable<double>>> queryableSource, CancellationToken cancellationToken = default);
    Task<double> GetSumAsync(SelectorRequestConfig<TEntity, double> requestConfig, CancellationToken cancellationToken = default);
    Task<double> GetSumAsync<G>(GroupingRequestConfig<TEntity, G, double> requestConfig, CancellationToken cancellationToken = default);
    Task<double> GetAverageAsync(SelectorRequestConfig<TEntity, double> requestConfig, CancellationToken cancellationToken = default);
    Task<double> GetAverageAsync<G>(GroupingRequestConfig<TEntity, G, double> requestConfig, CancellationToken cancellationToken = default);
    IAsyncEnumerable<T> GetAllGroupedAsStream<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest);
}