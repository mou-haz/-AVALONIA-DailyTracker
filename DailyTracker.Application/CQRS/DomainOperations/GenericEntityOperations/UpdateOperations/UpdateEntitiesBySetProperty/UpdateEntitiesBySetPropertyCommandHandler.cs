namespace DailyTracker.Application.DomainOperations;

internal class UpdateEntitiesBySetPropertyCommandHandler<TEntity> : ICommandHandler<UpdateEntitiesBySetPropertyCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;
    public UpdateEntitiesBySetPropertyCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(UpdateEntitiesBySetPropertyCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleUpdate(request.RequestConfig, request.PropertyCalls, cancellationToken)
            .ConfigureAwait(false);
    }

    protected void CheckCommandParams(UpdateEntitiesBySetPropertyCommand<TEntity> request)
    {
        Guard.IsNotNull(request.RequestConfig);
        Guard.IsNotNull(request.PropertyCalls);
    }

    protected async Task HandleUpdate(BaseRequestConfig<TEntity> requestConfig,PropertyCallExpressions<TEntity> callExpressions, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Update(requestConfig, callExpressions, cancellationToken)
            .ConfigureAwait(false);

        _messenger.Send(new EntitiesUpdateMessage<TEntity>(this, null));
    }
}