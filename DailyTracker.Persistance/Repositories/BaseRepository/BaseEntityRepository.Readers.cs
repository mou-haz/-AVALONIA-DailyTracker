using CommunityToolkit.Diagnostics;
using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    private Func<IQueryable<TEntity>, BaseRequestConfig<TEntity>, IQueryable<TEntity>> _customGetter { get; set; }
        = (dbSet, request) => dbSet.HandleQuery(request);

    public virtual IQueryable<TEntity> GetAll(BaseRequestConfig<TEntity> requestConfig = null)
        => _customGetter(DbSet, requestConfig);

    public virtual IAsyncEnumerable<TEntity> GetAllAsEnumerable(BaseRequestConfig<TEntity> queryRequest)
    {
        return GetAll(queryRequest).AsAsyncEnumerable();
    }

    public async virtual Task<IDictionary<TGroup, IEnumerable<TEntity>>> GetAllGrouped<TGroup>(GroupingRequestConfig<TEntity, TGroup, object> queryRequest, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.GroupBy);

        return await GetAll(queryRequest)
            .GroupBy(queryRequest.GroupBy)
            .ToDictionaryAsync(
                    group => group.Key,
                    group => group.AsEnumerable(),
                    cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual IQueryable<T> GetAllGroupedAs<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest)
    {
        var result =
            GetAll(queryRequest)
            .HandleGroupingQuery(queryRequest,false);

        return result;
    }

    public virtual IAsyncEnumerable<T> GetAllGroupedAsStream<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest)
    {
        var result =
            GetAll(queryRequest)
            .HandleGroupingQuery(queryRequest, false)
            .AsAsyncEnumerable();

        return result;
    }

    public async virtual Task<IDictionary<G, IEnumerable<T>>> GetAllGroupedAsDictionary<G, T>(GroupingRequestConfig<TEntity, G, T> queryRequest,CancellationToken cancellationToken)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.GroupBy);
        Guard.IsNotNull(queryRequest.Select);

        var result = await
            GetAll(queryRequest)
            .GroupBy(queryRequest.GroupBy)
            .HandleQuery(queryRequest.GetGroupingBaseRequest())
            .ToDictionaryAsync(
                group => group.Key,
                group => group.Select(queryRequest.Select.Compile()),
                cancellationToken)
            .ConfigureAwait(false);

        return result;
    }

    public async virtual Task<int> GetCount(BaseRequestConfig<TEntity> queryRequest, CancellationToken cancellationToken = default) =>
        await GetAll(queryRequest)
        .CountAsync(cancellationToken)
        .ConfigureAwait(false);

    public async virtual Task<TEntity> GetSingleByKey(BaseRequestConfig<TEntity> queryRequest, CancellationToken cancellationToken = default) =>
        await GetAll(queryRequest).FirstOrDefaultAsync(cancellationToken)
        .ConfigureAwait(false);

    public async virtual Task<TEntity> GetSingleById(long Id, CancellationToken cancellationToken = default) =>
         await DbSet.FindAsync(new object[] { Id }, cancellationToken).ConfigureAwait(false);

    public async virtual Task<TReturn> GetSingleAs<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.Select);

        return await GetAll(queryRequest)
            .Select(queryRequest.Select)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public virtual IQueryable<TReturn> GetAs<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, bool Distinict = true)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.Select);

        var result = GetAll(queryRequest)
            .Select(queryRequest.Select);

        if (Distinict)
        {
            result = result.Distinct();
        }
        return result;
    }

    public virtual IAsyncEnumerable<TReturn> GetAsEnumerableAsync<TReturn>(SelectorRequestConfig<TEntity, TReturn> queryRequest, bool Distinict = true)
    {
        Guard.IsNotNull(queryRequest);
        Guard.IsNotNull(queryRequest.Select);

        var result = GetAll(queryRequest)
            .Select(queryRequest.Select);

        if (Distinict)
        {
            result = result.Distinct();
        }

        return result.AsAsyncEnumerable();
    }

    public virtual IQueryable<TChild> GetChildren<TChild>(IHaveMany<TChild> parent, IEntityRepository<TChild> childActs) 
        where TChild : class, IHaveOne<TEntity>
    {
        var childParam = Expression.Parameter(typeof(TChild), "_child");

        return childActs.GetAll(new BaseRequestConfig<TChild>(
            Where: _ => _.GetParentId() == parent.Id,
            AdditionalConfig:
            new(IncludeAllChildren: true,
                GetNonChildrenOnly: true)));
    }

    public async virtual Task<double> GetSumAsync(SelectorRequestConfig<TEntity, double> requestConfig, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(requestConfig);
        Guard.IsNotNull(requestConfig.Select);

        var queryable = GetAll(requestConfig)
                .Select(requestConfig.Select);

        if (!await queryable.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        try
        {
            return await queryable
                .SumAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return 0;
        }
    }

    public async virtual Task<double> GetSumAsync<G>(GroupingRequestConfig<TEntity, G, double> requestConfig, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(requestConfig);

        var queryable = GetAll(requestConfig)
                .HandleGroupingQuery(requestConfig, false);

        if (!await queryable.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        try
        {
            return await queryable
                .SumAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return 0;
        }
    }

    public async virtual Task<double> GetAverageAsync(SelectorRequestConfig<TEntity, double> requestConfig, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(requestConfig);
        Guard.IsNotNull(requestConfig.Select);

        var queryable = GetAll(requestConfig)
                .Select(requestConfig.Select);

        if (!await queryable.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        try
        {
            return await queryable
                .AverageAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return 0;
        }
    }

    public async virtual Task<double> GetAverageAsync<G>(GroupingRequestConfig<TEntity, G, double> requestConfig, CancellationToken cancellationToken = default)
    {
        Guard.IsNotNull(requestConfig);

        var queryable = GetAll(requestConfig)
                .HandleGroupingQuery(requestConfig, false);
        
        if (!await queryable.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        try
        {
            return await queryable
                .AverageAsync(cancellationToken)
                .ConfigureAwait(false);
        }
        catch (InvalidOperationException)
        {
            return 0;
        }
    }

    public async virtual Task<int> GetCountAsync<T>(IQueryable<T> queryable,CancellationToken cancellationToken = default)
    {
        if (!await queryable.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        return await queryable.CountAsync(cancellationToken).ConfigureAwait(false);
    }

    public async virtual Task<double> GetSumAsync(Func<Task<IQueryable<double>>> queryableImpl, CancellationToken cancellationToken = default)
    {
        var _queryResult = await queryableImpl().ConfigureAwait(false);

        if (!await _queryResult.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        return await _queryResult
            .SumAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    public async virtual Task<double> GetAverageAsync(Func<Task<IQueryable<double>>> queryableImpl, CancellationToken cancellationToken = default)
    {
        var _queryResult = await queryableImpl().ConfigureAwait(false);

        if (!await _queryResult.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        return await _queryResult
            .AverageAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    //public async virtual Task<double> GetSumAsync(IQueryable<double> queryable, CancellationToken cancellationToken = default)
    //{
    //    if (!await queryable.AnyAsync().ConfigureAwait(false))
    //    {
    //        return 0;
    //    }

    //    return await queryable.SumAsync(cancellationToken).ConfigureAwait(false);
    //}

    //public async virtual Task<double> GetAverageAsync(IQueryable<double> queryable, CancellationToken cancellationToken = default)
    //{
    //    if (!await queryable.AnyAsync().ConfigureAwait(false))
    //    {
    //        return 0;
    //    }

    //    return await queryable.AverageAsync(cancellationToken).ConfigureAwait(false);
    //}
}