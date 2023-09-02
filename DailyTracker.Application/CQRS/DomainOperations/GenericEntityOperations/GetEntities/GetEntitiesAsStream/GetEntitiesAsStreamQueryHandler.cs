namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesAsStreamQueryHandler<TEntity, TReturn> : IStreamRequestHandler<GetEntitiesAsStreamQuery<TEntity, TReturn>, TReturn>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesAsStreamQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public IAsyncEnumerable<TReturn> Handle(GetEntitiesAsStreamQuery<TEntity, TReturn> query, CancellationToken cancellationToken)
    {
        return _entitiesRepository.GetAsEnumerableAsync(query.RequestConfig, query.Distinct);
    }
}