namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesStreamQueryHandler<TEntity> : IStreamRequestHandler<GetEntitiesStreamQuery<TEntity>, TEntity>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesStreamQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public IAsyncEnumerable<TEntity> Handle(GetEntitiesStreamQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return _entitiesRepository.GetAllAsEnumerable(query.RequestConfig);
    }
}