namespace DailyTracker.Application.DomainOperations;

internal class UpdateEntityCommandHandler<TEntity> : ICommandHandler<UpdateEntityCommand<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;
    private readonly IMessenger _messenger;
    public UpdateEntityCommandHandler(IEntityRepository<TEntity> entitiesRepository, IMessenger messenger)
    {
        _entitiesRepository = entitiesRepository;
        _messenger = messenger;
    }

    public async virtual Task Handle(UpdateEntityCommand<TEntity> request, CancellationToken cancellationToken)
    {
        CheckCommandParams(request);
        await HandleUpdate(request.Entity, cancellationToken).ConfigureAwait(false);
    }

    protected void CheckCommandParams(UpdateEntityCommand<TEntity> request)
    {
        Guard.IsNotNull(request.Entity);
    }

    protected async Task HandleUpdate(TEntity Entity, CancellationToken cancellationToken)
    {
        await _entitiesRepository.Update(Entity, cancellationToken).ConfigureAwait(false);
        _messenger.Send(new EntitiesUpdateMessage<TEntity>(this,new[] {Entity }));
    }
}