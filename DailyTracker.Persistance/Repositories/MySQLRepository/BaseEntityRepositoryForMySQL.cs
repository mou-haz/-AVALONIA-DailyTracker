namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepositoryForMySQL<TEntity> : BaseEntityRepository<TEntity> where TEntity : class, IBaseEntity
{
    public BaseEntityRepositoryForMySQL(DbContext _dbSource)
        : base(_dbSource) { }

}