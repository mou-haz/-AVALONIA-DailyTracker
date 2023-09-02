namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntityByKeyQueryHandler<TEntity> : IQueryHandler<GetEntityByKeyQuery<TEntity>, TEntity> where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntityByKeyQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<TEntity> Handle(GetEntityByKeyQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSingleByKey(query.RequestConfig, cancellationToken)
            .ConfigureAwait(false);
    }
}