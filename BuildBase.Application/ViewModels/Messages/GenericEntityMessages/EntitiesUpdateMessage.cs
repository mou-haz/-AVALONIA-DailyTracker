namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesUpdateMessage<TEntity> : EntitiesChangedMessage<TEntity>
{
    public object Sender;
    public EntitiesUpdateMessage(object sender,IEnumerable<TEntity> models)
        : base(models)
    {
        Sender = sender;
    }
}
