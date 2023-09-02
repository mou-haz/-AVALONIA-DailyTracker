namespace DailyTracker.Application.DomainOperations;

internal sealed class GetGroupedEntitiesAsStreamQueryHandler<TEntity, TGroup, TReturn> : IStreamRequestHandler<GetGroupedEntitiesAsStreamQuery<TEntity, TGroup, TReturn>, TReturn>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetGroupedEntitiesAsStreamQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public IAsyncEnumerable<TReturn> Handle(GetGroupedEntitiesAsStreamQuery<TEntity, TGroup, TReturn> query, CancellationToken cancellationToken)
    {
        return _entitiesRepository.GetAllGroupedAs(query.RequestConfig).ToAsyncEnumerable();
    }
}