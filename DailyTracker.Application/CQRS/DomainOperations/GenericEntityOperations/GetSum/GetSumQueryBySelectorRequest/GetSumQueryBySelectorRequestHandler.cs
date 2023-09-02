namespace DailyTracker.Application.DomainOperations;

internal sealed class GetSumQueryBySelectorRequestHandler<TEntity> : IQueryHandler<GetSumQueryBySelectorRequest<TEntity>, double>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetSumQueryBySelectorRequestHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<double> Handle(GetSumQueryBySelectorRequest<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSumAsync(query.RequestConfig, cancellationToken).ConfigureAwait(false);
    }
}
