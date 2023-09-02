namespace DailyTracker.Application.ViewModels;

public sealed partial class GenericChartFlyoutViewModel<TModel, TEntity>
{
    protected async override Task<ObservableCollection<ChartLineSeries>> GetCartesianChartSeries(CancellationToken cancellationToken)
    {
        var newSeries = await _mediator.CreateStream(new GetForSeriesQuery<TEntity>(
                new SeriesChartRequestConfig(
                    ChartFilter.GetCurrentFilter(),
                    GroupProperty,
                    SortProperty,
                    XAxisProperty,
                    AggregatorAttribute.aggregateTypes,
                    SelectedChartType,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new ObservableCollection<ChartLineSeries>(newSeries);
    }
}