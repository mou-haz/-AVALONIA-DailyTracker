namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesAddMessage<TEntity> : EntitiesChangedMessage<TEntity>
{
    public EntitiesAddMessage(IEnumerable<TEntity> models)
        : base(models)
    {
    }
}
