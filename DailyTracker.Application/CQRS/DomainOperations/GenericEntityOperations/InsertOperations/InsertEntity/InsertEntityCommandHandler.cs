namespace DailyTracker.Application.DomainOperations;

internal class InsertEntityCommandHandler<TEntity> : IQueryHandler<InsertEntityCommand<TEntity>, long>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;
    public InsertEntityCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task<long> Handle(InsertEntityCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        return await HandleInsertion(request.Entity, cancellationToken).ConfigureAwait(false);
    }

    protected void CheckCommandParams(InsertEntityCommand<TEntity> request)
    {
        Guard.IsNotNull(request.Entity);
    }

    protected async Task<long> HandleInsertion(TEntity entity, CancellationToken cancellationToken)
    {
        var id = await _entitiesRepository.Insert(entity, cancellationToken).ConfigureAwait(false);
        _messenger.Send(new EntitiesAddMessage<TEntity>(new[] { entity }));
        return id;
    }
}