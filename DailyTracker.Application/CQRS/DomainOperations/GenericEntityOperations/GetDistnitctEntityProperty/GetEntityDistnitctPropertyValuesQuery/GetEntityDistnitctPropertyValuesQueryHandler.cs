namespace DailyTracker.Application.DomainOperations;

internal sealed class GetEntityDistnitctPropertyValuesQueryHandler<TEntity> : IQueryHandler<GetEntityDistnitctPropertyValuesQuery<TEntity>, IEnumerable<object>> where TEntity : class, IBaseEntity
{
    private readonly IMediator _mediator;

    public GetEntityDistnitctPropertyValuesQueryHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IEnumerable<object>> Handle(GetEntityDistnitctPropertyValuesQuery<TEntity> query, CancellationToken cancellationToken)
    {
        var param = Expression.Parameter(typeof(TEntity));
        var _propExpression = Expression.Property(param, query.PropertyName);

        var suggested = await _mediator.CreateStream(new GetEntitiesAsStreamQuery<TEntity, object>(
            new SelectorRequestConfig<TEntity, object>(
                
                Where:
                Expression.Lambda<Func<TEntity, bool>>(
                    Expression.Call(
                        Expression.Call(
                            _propExpression,
                            nameof(string.ToLower),
                            null),
                        nameof(string.Contains),
                        null,
                        Expression.Constant(query.InclusionFilter.ToLower(),typeof(string)))
                    , param),

                Select: 
                Expression.Lambda<Func<TEntity, object>>(
                    _propExpression
                    , param)),
            true), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return suggested;
    }
}