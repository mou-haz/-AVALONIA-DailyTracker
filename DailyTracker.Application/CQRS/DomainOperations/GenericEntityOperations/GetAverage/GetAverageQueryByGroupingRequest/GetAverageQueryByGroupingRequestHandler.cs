namespace DailyTracker.Application.DomainOperations;

internal sealed class GetAverageQueryByGroupingRequestHandler<TEntity,G> : IQueryHandler<GetAverageQueryByGroupingRequest<TEntity,G>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetAverageQueryByGroupingRequestHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetAverageQueryByGroupingRequest<TEntity,G> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetAverageAsync(query.RequestConfig, cancellationToken).ConfigureAwait(false);
    }
}
