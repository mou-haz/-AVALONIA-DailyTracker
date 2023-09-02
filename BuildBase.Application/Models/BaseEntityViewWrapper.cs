namespace DailyTracker.Base.Application.Models;

public abstract class BaseEntityViewWrapper<TEntity> : BaseModel where TEntity : class, IBaseEntity
{
    protected TEntity BaseEntity
    {
        get => baseEntity as TEntity;
        set => baseEntity = value;
    }

    public virtual void UpdateBaseEntity(TEntity entity)
    {
        if (entity != null)
        {
            BaseEntity = entity;
        }
    }

    public BaseEntityViewWrapper<TEntity> UpdateSource(IBaseEntity entity)
    {
        if (entity is TEntity baseEntity)
        {
            UpdateBaseEntity(baseEntity);
        }

        return this;
    }

    /// <summary>
    /// Get finalized base entity for use in operations
    /// </summary>
    /// <returns></returns>
    public virtual TEntity GetBaseEntity() => BaseEntity;
}