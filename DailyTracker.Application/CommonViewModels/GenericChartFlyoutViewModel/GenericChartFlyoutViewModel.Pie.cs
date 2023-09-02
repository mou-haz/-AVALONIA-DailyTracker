namespace DailyTracker.Application.ViewModels;

public sealed partial class GenericChartFlyoutViewModel<TModel, TEntity>
{
    protected async override Task<ObservableCollection<ChartLineSeries>> GetPieChartSeries(CancellationToken cancellationToken)
    {
        var pointsStream = await _mediator.CreateStream(new GetForPieQuery<TEntity>(
                new PieChartRequestConfig(
                    ChartFilter.GetCurrentFilter(),
                    GroupProperty,
                    SortProperty,
                    AggregatorAttribute.aggregateTypes,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new ObservableCollection<ChartLineSeries>()
        {
            new ChartLineSeries("",new(pointsStream),SelectedChartType),
        };
    }
}