namespace DailyTracker.Application.DomainOperations;

internal class DeleteEntitiesCommandHandler<TEntity> : ICommandHandler<DeleteEntitiesCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;
    public DeleteEntitiesCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(DeleteEntitiesCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleDeletion(request.Entities, cancellationToken).ConfigureAwait(false);
    }

    protected void CheckCommandParams(DeleteEntitiesCommand<TEntity> request)
    {
        Guard.IsGreaterThan(request.Entities.Count(), 0);
    }

    protected async Task HandleDeletion(IEnumerable<TEntity> entities, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Delete(entities, cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        _messenger.Send(new EntitiesDeletedMessage<TEntity>(entities));
    }
}