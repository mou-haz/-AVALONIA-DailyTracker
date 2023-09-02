namespace DailyTracker.Application.DomainOperations;

internal sealed class GetCountQueryHandler<TEntity, TSelect> : IQueryHandler<GetCountQuery<TEntity, TSelect>, int>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetCountQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<int> Handle(GetCountQuery<TEntity, TSelect> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetCountAsync(query.Queryable, cancellationToken).ConfigureAwait(false);
    }
}