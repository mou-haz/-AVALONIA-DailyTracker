namespace DailyTracker.Application.DomainOperations;

internal sealed class GetForLvSeriesQueryHandler<TEntity> : IQueryHandler<GetForLvSeriesQuery<TEntity>, IQueryable<FullChartRequestDTO>> where TEntity : class, IBaseEntity
{
    private readonly IMediator _mediator;

    public GetForLvSeriesQueryHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task<IQueryable<FullChartRequestDTO>> Handle(GetForLvSeriesQuery<TEntity> query, CancellationToken cancellationToken)
    {
        var objectParameter = Expression.Parameter(typeof(TEntity), "_");
        var groupingExpress = Expression.Parameter(typeof(IGrouping<PartialChartRequestDTO, TEntity>), "group");

        var GroupPropExpression = Expression.Property(objectParameter, query.RequestConfig.GroupProperty.Name);
        var XAxisPropExpression = Expression.Property(objectParameter, query.RequestConfig.XAxisProperty.Name);

        var SortExpression = query.RequestConfig.aggregateType switch
        {
            AggregateTypes.Count => groupingExpress.GetCountForList<TEntity>(),
            AggregateTypes.Sum => groupingExpress.GetSumForList(Expression.Lambda<Func<TEntity, double>>(Expression.Property(objectParameter, query.RequestConfig.SortProperty.Name), objectParameter)),

            _ => groupingExpress.GetCountForList<TEntity>(),
        };

        return
            await _mediator.Send(new GetEntitiesGroupedAsQuery<TEntity, PartialChartRequestDTO, FullChartRequestDTO>(
                new GroupingRequestConfig<TEntity, PartialChartRequestDTO, FullChartRequestDTO>(
                    GroupBy:
                    Expression.Lambda<Func<TEntity, PartialChartRequestDTO>>(
                        Expression.New(
                            typeof(PartialChartRequestDTO).GetConstructor(new[] { typeof(object), typeof(object) }),
                            new Expression[]
                            {
                                    query.RequestConfig.GetAdjustedForGroupingMemberExpress(GroupPropExpression).ToReturnType(typeof(object)),
                                    query.RequestConfig.GetAdjustedForGroupingMemberExpress(XAxisPropExpression).ToReturnType(typeof(object))
                            }),
                        objectParameter),

                    GroupResultSelect:
                    Expression.Lambda<Func<IGrouping<PartialChartRequestDTO, TEntity>, FullChartRequestDTO>>(
                        Expression.New(
                            typeof(FullChartRequestDTO).GetConstructor(new[] { typeof(object), typeof(double), typeof(object) }),
                            new Expression[]
                            {
                                query.RequestConfig.GetAdjustedForDisplayMemberExpress(GroupPropExpression.GetMaxForProperty<TEntity>(groupingExpress),query.RequestConfig.GroupProperty.PropertyType).ToReturnType(typeof(object)),
                                SortExpression.ToReturnType(typeof(double)),
                                query.RequestConfig.GetAdjustedForDisplayMemberExpress(XAxisPropExpression.GetMaxForProperty<TEntity>(groupingExpress),query.RequestConfig.XAxisProperty.PropertyType).ToReturnType(typeof(object)),
                            })
        , groupingExpress))), cancellationToken)
            .ConfigureAwait(false);

    }
}