namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesEditStartMessage<TEntity> : ValueChangedMessage<IEnumerable<TEntity>>
{
    public EntitiesEditStartMessage(params TEntity[] models)
        : base(models)
    {
    }
}
