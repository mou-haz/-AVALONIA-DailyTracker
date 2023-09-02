namespace DailyTracker.Application.DomainOperations;

internal sealed class GetSumQueryHandler<TEntity> : IQueryHandler<GetSumQuery<TEntity>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetSumQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetSumQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSumAsync(query.QueryableSource,cancellationToken).ConfigureAwait(false);
    }
}
