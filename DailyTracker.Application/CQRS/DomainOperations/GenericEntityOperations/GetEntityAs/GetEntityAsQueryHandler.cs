namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntityAsQueryHandler<TEntity, TReturn> : IQueryHandler<GetEntityAsQuery<TEntity, TReturn>, TReturn>
    where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntityAsQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<TReturn> Handle(GetEntityAsQuery<TEntity, TReturn> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSingleAs(query.RequestConfig, cancellationToken)
            .ConfigureAwait(false);
    }
}