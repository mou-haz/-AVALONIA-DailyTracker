namespace DailyTracker.Base.Application.Messages;

public class EntitiesChangedMessage<TEntity> : ValueChangedMessage<IEnumerable<TEntity>>
{
    public EntitiesChangedMessage(IEnumerable<TEntity> models)
        : base(models)
    {
    }
}
