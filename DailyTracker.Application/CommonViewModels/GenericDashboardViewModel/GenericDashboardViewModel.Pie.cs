namespace DailyTracker.Application.ViewModels;

public abstract partial class GenericDashboardViewModel<TModel, TEntity>
{
    protected async Task LoadPieChartPoints(
        PropertyInfo PieGroupProperty,
        PropertyInfo PieSortProperty,
        AggregateTypes aggregateType,
        CancellationToken cancellationToken = default)
    {
        var piePointStream = await _mediator.CreateStream(
            new GetForPieQuery<TEntity>(
                new PieChartRequestConfig(
                    null,
                    PieGroupProperty,
                    PieSortProperty,
                    aggregateType,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            PieChartPoints = new(piePointStream);
            HavePiePoints = PieChartPoints.Any();
        }).ConfigureAwait(false);
    }

    protected async Task LoadPieChartPoints2(
        PropertyInfo PieGroupProperty,
        PropertyInfo PieSortProperty,
        AggregateTypes aggregateType,
        CancellationToken cancellationToken = default)
    {
        var piePointStream = _mediator.CreateStream(
            new GetForPieQuery<TEntity>(
                new PieChartRequestConfig(
                    null,
                    PieGroupProperty,
                    PieSortProperty,
                    aggregateType,
                    GetAdjustedForDisplayMemberExpress,
                    GetAdjustedForGroupingMemberExpress)),
            cancellationToken);

        //await ClearPieChartPointsAsync().ConfigureAwait(false);
        await DispatcherService.InvokeAsync(() =>
        {
            PieChartPoints.Clear();
        }).ConfigureAwait(false);

        if (await piePointStream.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() => HavePiePoints = true).ConfigureAwait(false);
        }

        await foreach (var _item in piePointStream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            await DispatcherService.InvokeAsync(() => PieChartPoints.Add(_item)).ConfigureAwait(false);
        }
    }
}