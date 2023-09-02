namespace DailyTracker.Application.DomainOperations;

internal class InsertEntitiesCommandHandler<TEntity> : ICommandHandler<InsertEntitiesCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;
    public InsertEntitiesCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(InsertEntitiesCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleInsertion(request.Entities, cancellationToken).ConfigureAwait(false);
    }

    protected void CheckCommandParams(InsertEntitiesCommand<TEntity> request)
    {
        Guard.IsNotNull(request.Entities);
        Guard.IsGreaterThan(request.Entities.Count(), 0);
    }

    protected async Task HandleInsertion(IEnumerable<TEntity> entities,CancellationToken cancellationToken)
    {
        await _entitiesRepository.Insert(entities, cancellationToken).ConfigureAwait(false);
        _messenger.Send(new EntitiesAddMessage<TEntity>(entities));
    }
}