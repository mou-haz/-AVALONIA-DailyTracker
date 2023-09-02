namespace DailyTracker.Application.DomainOperations;

internal sealed class GetSumQueryByGroupingRequestHandler<TEntity, G> : IQueryHandler<GetSumQueryByGroupingRequest<TEntity, G>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetSumQueryByGroupingRequestHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetSumQueryByGroupingRequest<TEntity, G> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSumAsync(query.RequestConfig, cancellationToken).ConfigureAwait(false);
    }
}
