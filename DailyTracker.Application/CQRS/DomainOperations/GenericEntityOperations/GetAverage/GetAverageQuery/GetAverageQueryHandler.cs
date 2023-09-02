namespace DailyTracker.Application.DomainOperations;

internal sealed class GetAverageQueryHandler<TEntity> : IQueryHandler<GetAverageQuery<TEntity>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetAverageQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetAverageQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetAverageAsync(query.QueryableSource, cancellationToken).ConfigureAwait(false);
    }
}
