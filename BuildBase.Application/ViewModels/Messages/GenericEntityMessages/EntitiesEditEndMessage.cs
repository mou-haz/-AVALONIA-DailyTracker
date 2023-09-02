namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesEditEndMessage<TEntity> : ValueChangedMessage<IEnumerable<TEntity>>
{
    public EntitiesEditEndMessage(params TEntity[] models)
        : base(models)
    {
    }
}