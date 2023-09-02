namespace DailyTracker.Persistance.Repositories;

public interface IRepositoryFactory
{
    IEntityRepository<T> GetGenericRepository<T>() where T : class, IBaseEntity;
    IBaseEntityRepository GetResositoryForType(Type entityType);
}
