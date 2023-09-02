namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepositoryForSQLite<TEntity> : BaseEntityRepository<TEntity> where TEntity : class, IBaseEntity
{
    public BaseEntityRepositoryForSQLite(DbContext _dbSource)
        : base(_dbSource) { }

}