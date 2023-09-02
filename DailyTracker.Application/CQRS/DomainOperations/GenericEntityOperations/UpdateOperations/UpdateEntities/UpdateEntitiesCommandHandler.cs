namespace DailyTracker.Application.DomainOperations;

internal class UpdateEntitiesCommandHandler<TEntity> : ICommandHandler<UpdateEntitiesCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;

    public UpdateEntitiesCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(UpdateEntitiesCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleUpdate(request.Entities, cancellationToken).ConfigureAwait(false);
    }

    protected void CheckCommandParams(UpdateEntitiesCommand<TEntity> request)
    {
        Guard.IsGreaterThan(request.Entities.Count(), 0);
    }

    protected async Task HandleUpdate(IEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Update(entities, cancellationToken).ConfigureAwait(false);
        _messenger.Send(new EntitiesUpdateMessage<TEntity>(this, entities));
    }
}