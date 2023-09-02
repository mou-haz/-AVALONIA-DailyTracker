namespace DailyTracker.Application.ViewModels;

public interface IChartFlyoutHandler
{
    DomainEntityFilterBase ChartFilter { get; }
    Task<ObservableCollection<ChartLineSeries>> GetPieCharts(PieChartRequestConfig chartRequestConfig,
        ChartType SelectedChartType, 
        CancellationToken cancellationToken);
    Task<ObservableCollection<ChartLineSeries>> GetSeriesCharts(SeriesChartRequestConfig chartRequestConfig, CancellationToken cancellationToken);
}

public sealed class ChartFlyoutHandler<TEntity> : IChartFlyoutHandler where TEntity : class, IBaseEntity
{
    private readonly IMediator _mediator;
    private readonly DomainEntityFilter<TEntity> _chartFilter;

    public ChartFlyoutHandler(IMediator mediator, DomainEntityFilter<TEntity> chartFilter)
    {
        _mediator = mediator;
        _chartFilter = chartFilter;
    }

    public DomainEntityFilterBase ChartFilter => _chartFilter;

    public async Task<ObservableCollection<ChartLineSeries>> GetPieCharts(
        PieChartRequestConfig chartRequestConfig,
        ChartType SelectedChartType,
        CancellationToken cancellationToken)
    {
        var pointsStream = await _mediator
            .CreateStream(new GetForPieQuery<TEntity>(chartRequestConfig), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new()
        {
            new ChartLineSeries("",new(pointsStream),SelectedChartType),
        };
    }

    public async Task<ObservableCollection<ChartLineSeries>> GetSeriesCharts(
        SeriesChartRequestConfig chartRequestConfig,
        CancellationToken cancellationToken)
    {
        var newSeries = await _mediator
            .CreateStream(new GetForSeriesQuery<TEntity>(chartRequestConfig), cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        return new(newSeries);
    }
}
