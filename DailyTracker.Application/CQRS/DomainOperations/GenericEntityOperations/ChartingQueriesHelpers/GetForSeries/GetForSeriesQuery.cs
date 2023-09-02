namespace DailyTracker.Application.DomainOperations;

internal sealed record GetForSeriesQuery<TEntity>(SeriesChartRequestConfig RequestConfig) : IStreamRequest<ChartLineSeries> where TEntity : class, IBaseEntity;