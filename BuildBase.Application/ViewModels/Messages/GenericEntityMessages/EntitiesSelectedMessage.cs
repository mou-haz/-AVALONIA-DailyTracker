namespace DailyTracker.Base.Application.Messages;

public sealed class EntitiesSelectedMessage<TEntity> : ValueChangedMessage<IEnumerable<TEntity>>
{
    public EntitiesSelectedMessage(params TEntity[] models)
        : base(models)
    {
    }
}
