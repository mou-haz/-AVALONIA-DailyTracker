namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesGroupsQueryHandler<TEntity, TGroup> : IQueryHandler<GetEntitiesGroupsQuery<TEntity, TGroup>, IDictionary<TGroup, IEnumerable<TEntity>>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesGroupsQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<IDictionary<TGroup, IEnumerable<TEntity>>> Handle(GetEntitiesGroupsQuery<TEntity, TGroup> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetAllGrouped(query.RequestConfig, cancellationToken)
            .ConfigureAwait(false);
    }
}