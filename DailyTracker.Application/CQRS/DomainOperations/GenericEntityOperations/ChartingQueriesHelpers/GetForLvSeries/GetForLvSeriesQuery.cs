using System.Linq;

namespace DailyTracker.Application.DomainOperations;

internal sealed record GetForLvSeriesQuery<TEntity>(SeriesChartRequestConfig RequestConfig) : QueryBase<IQueryable<FullChartRequestDTO>> where TEntity : class, IBaseEntity;