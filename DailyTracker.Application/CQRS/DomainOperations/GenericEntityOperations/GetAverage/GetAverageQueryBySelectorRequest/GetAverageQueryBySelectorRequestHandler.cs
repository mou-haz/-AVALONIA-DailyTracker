namespace DailyTracker.Application.DomainOperations;

internal sealed class GetAverageQueryBySelectorRequestHandler<TEntity> : IQueryHandler<GetAverageQueryBySelectorRequest<TEntity>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetAverageQueryBySelectorRequestHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetAverageQueryBySelectorRequest<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetAverageAsync(query.RequestConfig, cancellationToken).ConfigureAwait(false);
    }
}
