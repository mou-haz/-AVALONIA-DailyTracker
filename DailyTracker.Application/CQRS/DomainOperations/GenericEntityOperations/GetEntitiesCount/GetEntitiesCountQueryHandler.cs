namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesCountQueryHandler<TEntity> : IQueryHandler<GetEntitiesCountQuery<TEntity>, int> where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesCountQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<int> Handle(GetEntitiesCountQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetCount(query.RequestConfig, cancellationToken)
            .ConfigureAwait(false);
    }
}