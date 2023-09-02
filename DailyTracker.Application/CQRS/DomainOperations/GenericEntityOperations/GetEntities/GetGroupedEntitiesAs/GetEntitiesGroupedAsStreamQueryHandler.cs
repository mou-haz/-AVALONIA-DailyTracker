namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesGroupedAsStreamQueryHandler<TEntity, TGroup, TReturn> : IStreamRequestHandler<GetEntitiesGroupedAsStreamQuery<TEntity, TGroup, TReturn>, TReturn>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesGroupedAsStreamQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public IAsyncEnumerable<TReturn> Handle(GetEntitiesGroupedAsStreamQuery<TEntity, TGroup, TReturn> query, CancellationToken cancellationToken)
    {
        return _entitiesRepository.GetAllGroupedAsStream(query.RequestConfig);
    }
}