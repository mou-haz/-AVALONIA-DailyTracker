namespace DailyTracker.Application.DomainOperations;

internal sealed record GetForPieQuery<TEntity>(PieChartRequestConfig RequestConfig) : IStreamRequest<ChartDataPoint> where TEntity : class, IBaseEntity;