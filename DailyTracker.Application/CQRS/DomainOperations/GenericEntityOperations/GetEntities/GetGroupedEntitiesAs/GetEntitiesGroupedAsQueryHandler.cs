namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntitiesGroupedAsQueryHandler<TEntity, TGroup, TReturn> : IQueryHandler<GetEntitiesGroupedAsQuery<TEntity, TGroup, TReturn>, IQueryable<TReturn>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntitiesGroupedAsQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<IQueryable<TReturn>> Handle(GetEntitiesGroupedAsQuery<TEntity, TGroup, TReturn> query, CancellationToken cancellationToken)
    {
        await Task.Delay(0, cancellationToken).ConfigureAwait(false);
        return _entitiesRepository.GetAllGroupedAs(query.RequestConfig);
    }
}
