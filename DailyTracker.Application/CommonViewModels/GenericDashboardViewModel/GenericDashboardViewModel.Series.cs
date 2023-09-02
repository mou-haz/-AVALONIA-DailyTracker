namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDashboardViewModel<TModel, TEntity>
{
    protected async Task LoadLineChartPoints2(
            PropertyInfo LineGroupProperty,
            PropertyInfo LineXAxisProperty,
            PropertyInfo LineSortProperty,
            AggregateTypes aggregateType,
            ChartType chartType,
            Expression<Func<TEntity, bool>> QueryFilter = null,
            CancellationToken cancellationToken = default)
    {
        var lineChartSeriesStream = await _mediator.CreateStream(
            new GetForSeriesQuery<TEntity>(
                new SeriesChartRequestConfig(
                    QueryFilter,
                    LineGroupProperty,
                    LineSortProperty,
                    LineXAxisProperty,
                    aggregateType,
                    chartType,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() => LineChartSeries = new(lineChartSeriesStream))
            .ConfigureAwait(false);
    }

    protected async Task LoadLineChartPoints(
            PropertyInfo LineGroupProperty,
            PropertyInfo LineXAxisProperty,
            PropertyInfo LineSortProperty,
            AggregateTypes aggregateType,
            ChartType chartType,
            Expression<Func<TEntity, bool>> QueryFilter = null,
            CancellationToken cancellationToken = default)
    {
        var lineChartSeriesStream = _mediator.CreateStream(
            new GetForSeriesQuery<TEntity>(
                new SeriesChartRequestConfig(
                    QueryFilter,
                    LineGroupProperty,
                    LineSortProperty,
                    LineXAxisProperty,
                    aggregateType,
                    chartType,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)),
            cancellationToken);

        await ClearLineChartSeriesAsync().ConfigureAwait(false);

        await foreach (var _item in lineChartSeriesStream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() =>
            {
                LineChartSeries.Add(_item);
                if (!HaveLineChartSeries)
                {
                    HaveLineChartSeries = true;
                }
            }).ConfigureAwait(false);
        }
    }
}

/* LvSeries Implementation
 
    //protected async Task LoadLvLineChartPoints(
    //        PropertyInfo LineGroupProperty,
    //        PropertyInfo LineXAxisProperty,
    //        PropertyInfo LineSortProperty,
    //        AggregateTypes aggregateType,
    //        ChartType chartType,
    //        CancellationToken cancellationToken = default)
    //{
    //    var lineChartSeriesStream = (await _mediator.Send(
    //        new GetForLvSeriesQuery<TEntity>(
    //            new SeriesChartRequestConfig<TEntity>(
    //                LineGroupProperty,
    //                LineSortProperty,
    //                LineXAxisProperty,
    //                aggregateType,
    //                chartType,
    //                GetAdjustedForDisplayMemberExpress,
    //                GetAdjustedForGroupingMemberExpress)),
    //        cancellationToken))
    //        .AsEnumerable();

    //    var labels = lineChartSeriesStream.Select(_ => _.XAxisCompare).Distinct();
    //    XAxes = new[] { new Axis() {
    //        Labels = labels.Select(_ => _.ToString()).ToList()} };

    //    LvSeries = new(lineChartSeriesStream.GroupBy(_ => _.GroupProperty)
    //        .ToDictionary(
    //        groupKey => groupKey.Key,
    //        val => labels.Select(_ => val.Where(item => item.XAxisCompare.Equals(_)).FirstOrDefault(_ => true,new(null, 0, null)).SortProperty))
    //        .Select(_ => new LineSeries<double>()
    //        {
    //            Values = _.Value,
    //            Name = _.Key.ToString(),
    //        }));

    //    //var groupedRequests = lineChartSeriesStream
    //    //    .GroupBy(x => x.GroupProperty)
    //    //    .Select(group => new {
    //    //        GroupProperty = group.Key,
    //    //        Requests = group.ToList()
    //    //    })
    //    //    .ToList();

    //    //LvSeries.Clear();
    //    ////make list of keyvalue pairs based on XAxis (labels .Select (new KEyvaluePai(_ => _, 0)
    //    //foreach (var group in groupedRequests)
    //    //{
    //    //    var missingXAxisCompares = labels.Except(group.Requests.Select(x => x.XAxisCompare));

    //    //    foreach (var missingXAxisCompare in missingXAxisCompares)
    //    //    {
    //    //        group.Requests.Add(new(group.GroupProperty, 0, missingXAxisCompare));
    //    //    }

    //    //    LvSeries.Add(new LineSeries<double>()
    //    //    {
    //    //        Values = group.Requests.OrderBy(_ => _.XAxisCompare).Select(_ => _.SortProperty).ToList()
    //    //    });
    //    //}

    //}
 */