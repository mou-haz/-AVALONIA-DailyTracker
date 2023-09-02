namespace DailyTracker.Application.DomainOperations;

internal class DeleteEntitiesByRequestCommandHandler<TEntity> : ICommandHandler<DeleteEntitiesByRequestCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    protected readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;

    public DeleteEntitiesByRequestCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(DeleteEntitiesByRequestCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleDeletion(request.RequestConfig, request.CascadeDelete, cancellationToken)
            .ConfigureAwait(false);
    }

    protected void CheckCommandParams(DeleteEntitiesByRequestCommand<TEntity> request)
    {
        Guard.IsNotNull(request.RequestConfig);
    }

    protected async Task HandleDeletion(BaseRequestConfig<TEntity> requestConfig,bool cascadeDelete, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Delete(requestConfig, cascadeDelete, cancellationToken)
            .ConfigureAwait(false);
        _messenger.Send(new EntitiesDeletedMessage<TEntity>(null));
    }
}