using System.Linq.Expressions;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.Application.Common.CommonViewModels.GenericChartFlyoutViewModel.EntityChartUseCases.GetForSeries;
using DailyTracker.Application.Common.CommonViewModels.GenericDashboardViewModel;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.Utilities.Charting.ChartingQueries;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.Utilities.Enums;
using DailyTracker.Base.Application.Utilities.Navigation.NavigableInterfaces;
using DailyTracker.Base.Application.ViewModels.Base.ViewModelBase;
using DailyTracker.Base.Domain.Attributes.Aggregator;
using DailyTracker.Base.Domain.Common.AsyncEnumerableHelpers;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;
using DailyTracker.Base.Domain.Entities.BaseEntity;
using DailyTracker.Base.Domain.Enums;
using DailyTracker.Domain.Entities.FinanceEntity;
using DailyTracker.Domain.Entities.TodoEntity;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class ChartingExViewModel(ICommonServices commonServices) : ViewModelBase(commonServices), INavigatedTo
{
    [ObservableProperty]
    private ObservableRangedCollection<ChartDataPoint> _pieChartPoints = [];
    
    [ObservableProperty]
    private ObservableRangedCollection<ChartLineSeries> _todosLineChartSeries = [];

    [ObservableProperty]
    private ObservableRangedCollection<ChartLineSeries> _financesLineChartSeries = [];

    [ObservableProperty] private ChartLineSeries _financesLineChartSeriesEx = new();

    public async Task OnNavigatedTo(object? parameter)
    {
        await LoadPieChartPoints(
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Duration)),
            AggregateTypes.Sum,
            20,
            //null,
            todo => todo.DoneDate.Value.Year == 2024,
            cancellationToken: default).ConfigureAwait(false);

        await LoadFinancesDashboardSeries(default).ConfigureAwait(false);

        await LoadTodoLineSeries(default).ConfigureAwait(false);
    }
    
    protected async ValueTask LoadFinancesDashboardSeries(CancellationToken cancellationToken = default)
    {
        var lineChartSeriesStream = Mediator.CreateStream<GetForSeriesQuery<FinanceEntity>, ChartLineSeries>(
            new GetForSeriesQuery<FinanceEntity>(
                new SeriesChartRequestConfig(
                    (Expression<Func<FinanceEntity,bool>>)(finance => finance.DoneDate.Value.Year == 2024),

                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.Type)),

                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.AdjustedPaid)),

                    typeof(FinanceEntity).GetProperty(nameof(FinanceEntity.DueDate)),

                    AggregateTypes.Sum,

                    ChartType.Column,

                    null,
                    GenericDashboardViewModel<FinanceEntity>.GetAdjustedForDisplayMemberExpress,
                    GenericDashboardViewModel<FinanceEntity>.GetAdjustedForGroupingMemberExpress)),
            cancellationToken);

        var sourceAggregated = lineChartSeriesStream
                .WithLastItemsAggregated(2,
                    ChartLineSeries.AggregateChartLineSeries,
                    (aggregated) =>
                    {
                        //WARN: syncfusion series depend on order of points to draw lines, so need to take care of sorting
                        aggregated.Points.Sort(
                            (point1, point2) => point1.Name is IComparable xComparable
                                ? xComparable.CompareTo(point2.Name)
                                : point1.ToString().CompareTo(point2));

                        return aggregated;
                    });

        await FinancesLineChartSeries.SyncWithNewSourceAsync(
            sourceAggregated,
            new ObservableRangedCollection<ChartLineSeries>.AsyncObservableRangedCollectionSyncSettings(
                ActionToUITask,
                UpdateAction: (oldValue, newValue) => oldValue.SyncPointsAsync(newValue.Points,
                    ActionToUITask,
                    cancellationToken)),
            new ChartSeriesEqualityByDisplayNameComparer(), cancellationToken).ConfigureAwait(false);

        if (FinancesLineChartSeries.Count > 0)
        {

            await ExecuteUITaskAsync(() =>
            {
                var newSeries = new ChartLineSeries(
                    "Net",
                    FinancesLineChartSeries
                        .Where(x => x.DisplayName != FinanceType.Transfer.ToString())
                        .SelectMany(s => s.Points)
                        .GroupBy(p => p.Name)
                        .Select(p => new ChartDataPoint(p.Key, p.Sum(_group => _group.Value)))
                        .AsObservableRangedCollection(),
                    ChartType.Column);

                FinancesLineChartSeries.Add(newSeries);
                FinancesLineChartSeriesEx = newSeries;

            }).ConfigureAwait(false);
        }
   
        async Task ActionToUITask(Action action)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(15, cancellationToken).ConfigureAwait(false);

            await _dispatcherService.InvokeAsync(() =>
            {
                action();
            }, DispatcherPriority.Low).ConfigureAwait(false);
        } 
    }

    private ValueTask LoadTodoLineSeries(CancellationToken cancellationToken = default)
    {
        var sourceAggregated = LoadLineChartPoints<TodoEntity>(
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Category)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.DoneDate)),
            typeof(TodoEntity).GetProperty(nameof(TodoEntity.Duration)),
            AggregateTypes.Sum,
            ChartType.SPline,
            todo => todo.Done,
            20,
            cancellationToken);

        return TodosLineChartSeries.SyncWithNewSourceAsync(
            sourceAggregated,
            new(ActionToUiTask,
                UpdateAction:
                (oldValue, newValue) => oldValue.SyncPointsAsync(newValue.Points,
                    ActionToUiTask,
                    cancellationToken)),
            new ChartSeriesEqualityByDisplayNameComparer(), cancellationToken);
        
        async Task ActionToUiTask(Action action)
        {
            cancellationToken.ThrowIfCancellationRequested();

            await Task.Delay(15, cancellationToken).ConfigureAwait(false);

            await ExecuteUITaskAsync(action, DispatcherPriority.Low).ConfigureAwait(false);
        }
    }
    
    protected ValueTask LoadPieChartPoints(
        PropertyInfo pieGroupProperty,
        PropertyInfo pieSortProperty,
        AggregateTypes aggregateType,
        int? maxCount = 20,
        Expression<Func<TodoEntity, bool>> filter = null,
        CancellationToken cancellationToken = default)
    {
        var limitConfiguration = maxCount is null
            ? null
            : ChartDataPoint.LimitAggregateConfiguration(maxCount.Value);

        var piePointStream = Mediator.CreateStream<DailyTracker.Application.Common.CommonViewModels.GenericChartFlyoutViewModel.EntityChartUseCases.GetForPie.GetForPieQuery<TodoEntity>, ChartDataPoint>(
            new DailyTracker.Application.Common.CommonViewModels.GenericChartFlyoutViewModel.EntityChartUseCases.GetForPie.GetForPieQuery<TodoEntity>(
                new PieChartRequestConfig(
                    filter,
                    pieGroupProperty,
                    pieSortProperty,
                    aggregateType,
                    limitConfiguration,
                    GenericDashboardViewModel<TodoEntity>.GetAdjustedForDisplayMemberExpress,
                    GenericDashboardViewModel<TodoEntity>.GetAdjustedForGroupingMemberExpress)),
            cancellationToken);

        return PieChartPoints.SyncWithNewSourceAsync(
            piePointStream,
            new (ActionToUiTask),
            cancellationToken: cancellationToken);

        async Task ActionToUiTask(Action action)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            await Task.Delay(5, cancellationToken).ConfigureAwait(false);
            
            await _dispatcherService.InvokeAsync(action, DispatcherPriority.Low).ConfigureAwait(false);
        }
    }
    
    protected IAsyncEnumerable<ChartLineSeries> LoadLineChartPoints<TEntity>(
        PropertyInfo lineGroupProperty,
        PropertyInfo lineXAxisProperty,
        PropertyInfo lineSortProperty,
        AggregateTypes aggregateType,
        ChartType chartType,
        Expression<Func<TEntity, bool>> queryFilter = null,
        int? maxCount = 20,
        CancellationToken cancellationToken = default) where TEntity : class,IBaseEntity
    {
        var lineChartSeriesStream = Mediator.CreateStream<GetForSeriesQuery<TEntity>, ChartLineSeries>(
                new GetForSeriesQuery<TEntity>(
                    new SeriesChartRequestConfig(
                        queryFilter,
                        lineGroupProperty,
                        lineSortProperty,
                        lineXAxisProperty,
                        aggregateType,
                        chartType,
                        null,
                        GenericDashboardViewModel<TEntity>.GetAdjustedForDisplayMemberExpress,
                        GenericDashboardViewModel<TEntity>.GetAdjustedForGroupingMemberExpress)),
                cancellationToken);

        var sourceAggregated = maxCount is null
            ? lineChartSeriesStream
            : lineChartSeriesStream
            .WithLastItemsAggregated(maxCount.Value,
            ChartLineSeries.AggregateChartLineSeries,
            (aggregated) =>
            {
                //WARN: syncfusion series depend on order of points to draw lines, so need to take care of sorting
                aggregated.Points.Sort(
                    (point1, point2) => point1.Name is IComparable xComparable
                    ? xComparable.CompareTo(point2.Name)
                    : point1.ToString().CompareTo(point2));

                return aggregated;
            });

        return sourceAggregated;
        
        async Task ActionToUiTask(Action action)
        {
            cancellationToken.ThrowIfCancellationRequested();
            
            await Task.Delay(15, cancellationToken).ConfigureAwait(false);

            await _dispatcherService.InvokeAsync(() =>
            {
                action();
            }, DispatcherPriority.Low).ConfigureAwait(false);
        }
    }
}