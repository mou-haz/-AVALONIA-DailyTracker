namespace DailyTracker.Persistance.Repositories;


public partial class BaseEntityRepository<TEntity> : IEntityRepository<TEntity> where TEntity : class, IBaseEntity
{
    public readonly record struct GenericActsInfo(bool lazyLoad, Func<TEntity, IEnumerable<BaseEntity>> childrenGetter, IBaseEntityRepository genericActs);

}