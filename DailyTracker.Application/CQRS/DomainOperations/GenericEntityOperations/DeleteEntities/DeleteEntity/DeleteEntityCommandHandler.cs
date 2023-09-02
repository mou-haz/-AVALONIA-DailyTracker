namespace DailyTracker.Application.DomainOperations;

internal class DeleteEntityCommandHandler<TEntity> : ICommandHandler<DeleteEntityCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;

    public DeleteEntityCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(DeleteEntityCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleDeletion(request.Entity, cancellationToken)
            .ConfigureAwait(false);
    }

    protected void CheckCommandParams(DeleteEntityCommand<TEntity> request)
    {
        Guard.IsNotNull(request.Entity);
    }

    protected async Task HandleDeletion(TEntity entity, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Delete(entity, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
        _messenger.Send(new EntitiesDeletedMessage<TEntity>(new[] { entity }));
    }
}