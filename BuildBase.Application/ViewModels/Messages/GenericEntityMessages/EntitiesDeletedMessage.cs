namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesDeletedMessage<TEntity> : EntitiesChangedMessage<TEntity>
{
    public EntitiesDeletedMessage(IEnumerable<TEntity> models)
        : base(models)
    {
    }
}
