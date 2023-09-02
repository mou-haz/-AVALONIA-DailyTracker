namespace DailyTracker.Application.DomainOperations;

internal sealed class GetForPieQueryHandler<TEntity> : IStreamRequestHandler<GetForPieQuery<TEntity>, ChartDataPoint> where TEntity : class, IBaseEntity
{
    private readonly IMediator _mediator;

    public GetForPieQueryHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public IAsyncEnumerable<ChartDataPoint> Handle(GetForPieQuery<TEntity> query, CancellationToken cancellationToken)
    {
        var objectParameter = Expression.Parameter(typeof(TEntity), "_");
        var groupingExpress = Expression.Parameter(typeof(IGrouping<object, TEntity>), "group");

        var GroupPropExpression = Expression.Property(objectParameter, query.RequestConfig.GroupProperty.Name);

        var SortExpression = query.RequestConfig.AggregateType switch
        {
            AggregateTypes.Count => groupingExpress.GetCountForList<TEntity>(),
            AggregateTypes.Sum => groupingExpress.GetSumForList(Expression.Lambda<Func<TEntity, double>>(Expression.Property(objectParameter, query.RequestConfig.SortProperty.Name), objectParameter)),

            _ => groupingExpress.GetCountForList<TEntity>(),
        };

        return _mediator.CreateStream(new GetGroupedEntitiesAsStreamQuery<TEntity, object, ChartDataPoint>(
                new GroupingRequestConfig<TEntity, object, ChartDataPoint>(
                    Where: query.RequestConfig.QueryFilter as Expression<Func<TEntity,bool>>,

                    GroupBy:
                    Expression.Lambda<Func<TEntity, object>>(
                        query.RequestConfig.GetAdjustedForGroupingMemberExpress(GroupPropExpression).ToReturnType(typeof(object)),
                        objectParameter),

                    GroupResultOrderByDesc:
                    new List<Expression<Func<IGrouping<object, TEntity>, object>>>(){
                        Expression.Lambda<Func<IGrouping<object, TEntity>, object>>(
                            SortExpression.ToReturnType(typeof(object)),
                            groupingExpress) },

                    GroupResultSelect:
                    Expression.Lambda<Func<IGrouping<object, TEntity>, ChartDataPoint>>(
                        Expression.New(
                            typeof(ChartDataPoint).GetConstructor(new[] { typeof(object), typeof(double) }),
                            new Expression[]
                            {
                                    query.RequestConfig.GetAdjustedForDisplayMemberExpress(
                                        GroupPropExpression.GetMaxForProperty<TEntity>(groupingExpress),
                                        query.RequestConfig.GroupProperty.PropertyType).ToReturnType(typeof(object)),
                                    SortExpression.ToReturnType(typeof(double))
                            })
                        , groupingExpress))),
                        cancellationToken);

    }
}