namespace DailyTracker.Application.DomainOperations;

internal sealed class GetDistnitctEntityPropertyQueryHandler<TEntity> : IQueryHandler<GetDistnitctEntityPropertyQuery<TEntity>, IEnumerable<object>> where TEntity : class, IBaseEntity
{
    private readonly IMediator _mediator;

    public GetDistnitctEntityPropertyQueryHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IEnumerable<object>> Handle(GetDistnitctEntityPropertyQuery<TEntity> query, CancellationToken cancellationToken)
    {
        var param = Expression.Parameter(typeof(TEntity));

        var suggested = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<TEntity, object>(
            new SelectorRequestConfig<TEntity, object>(
                Select:
                Expression.Lambda<Func<TEntity, object>>(
                    Expression.Property(param, query.PropertyName)
                    , param)),
            true), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return suggested;
    }
}
