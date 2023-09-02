namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntityByIdQueryHandler<TEntity> : IQueryHandler<GetEntityByIdQuery<TEntity>, TEntity> where TEntity : class, IBaseEntity
{
    private readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetEntityByIdQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async Task<TEntity> Handle(GetEntityByIdQuery<TEntity> query, CancellationToken cancellationToken)
    {
        return await _entitiesRepository.GetSingleById(query.EntityId, cancellationToken)
            .ConfigureAwait(false);
    }
}