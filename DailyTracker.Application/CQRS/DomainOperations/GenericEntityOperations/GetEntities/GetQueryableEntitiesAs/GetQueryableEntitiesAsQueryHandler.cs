namespace DailyTracker.Application.DomainOperations;

internal sealed class GetQueryableEntitiesAsQueryHandler<TEntity, TReturn> : IQueryHandler<GetQueryableEntitiesAsQuery<TEntity, TReturn>, IQueryable<TReturn>>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetQueryableEntitiesAsQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<IQueryable<TReturn>> Handle(GetQueryableEntitiesAsQuery<TEntity, TReturn> query, CancellationToken cancellationToken)
    {
        await Task.Delay(0, cancellationToken).ConfigureAwait(false);
        return _entitiesRepository.GetAs(query.RequestConfig,query.Distinct);
    }
}