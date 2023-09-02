using DailyTracker.Base.Domain.Helpers;
using Dapper;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    public BaseEntityRepository(DbContext _dbSource, bool _autoGeneratePrimaryColumn = false)
    {
        DbSource = _dbSource;
        autoGeneratePrimaryColumn = _autoGeneratePrimaryColumn;
    }

    protected readonly bool autoGeneratePrimaryColumn;

    protected readonly DbContext DbSource;
    protected DbSet<TEntity> DbSet => DbSource.Set<TEntity>();

    public BaseEntityRepository<TEntity> ConfigureBaseGetter(Func<IQueryable<TEntity>,BaseRequestConfig<TEntity>,IQueryable<TEntity>> customGetter)
    {
        _customGetter = customGetter;
        return this;
    }

    public BaseEntityRepository<TEntity> ConfigureChildHandler<Child>(IEntityRepository<Child> childHandler,Func<TEntity,ICollection<Child>> childGetter,bool lazyLoad = false)
        where Child : BaseEntity
    {
        var childType = typeof(Child);
        _childActs.TryAdd(
            childType,
            new GenericActsInfo(
                lazyLoad,
                childGetter,
                GetChildActs(childType, childHandler)));

        return this;
    }

    private IBaseEntityRepository GetChildActs(Type childType, IBaseEntityRepository childHandler)
    {
        if (!typeof(IHaveMany<>).MakeGenericType(childType).IsAssignableFrom(typeof(TEntity)))
        {
            throw new ArgumentException("type of child must be type that parent has many of ");
        }

        if (childHandler != null)
        {
            return childHandler;
        }

        if (childType == typeof(TEntity))
        {
            return this;
        }

        throw new ArgumentException("not defined Acts");
    }

    private Dictionary<Type,GenericActsInfo> _childActs { get; } = new();

    public async Task<IEnumerable<TResult>> QueryAsync<TResult>(string Sql, object param, IDbTransaction transaction)
    {
        return await DbSource.Database.GetDbConnection().QueryAsync<TResult>(Sql, param, transaction).ConfigureAwait(false);
    }
    public async Task Execute(string Sql, object param, IDbTransaction transaction)
    {
        await DbSource.Database.GetDbConnection().ExecuteAsync(Sql, param, transaction).ConfigureAwait(false);
    }

    #region Dispose
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (DbSource != null)
            {
                DbSource.Dispose();
            }
        }
    }
    #endregion
}