namespace DailyTracker.Application.DomainOperations;

internal sealed class GetQueryableEntitiesQueryHandler<TEntity> : IQueryHandler<GetQueryableEntitiesQuery<TEntity>, IQueryable<TEntity>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetQueryableEntitiesQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<IQueryable<TEntity>> Handle(GetQueryableEntitiesQuery<TEntity> query, CancellationToken cancellationToken)
    {
        await Task.Delay(0, cancellationToken).ConfigureAwait(false);
        return _entitiesRepository.GetAll(query.RequestConfig);
    }
}