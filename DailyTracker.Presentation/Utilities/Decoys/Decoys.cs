using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.CommonViewModels.GenericAuxillaryViewModel;
using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.FinancesDashboard;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Finances.ViewModels.DetailsViewModel;
using DailyTracker.Application.Notifications.Monitors.AlertsMonitor;
using DailyTracker.Application.Notifications.Monitors.Helpers;
using DailyTracker.Application.Notifications.Monitors.NotificationsMonitor;
using DailyTracker.Application.Notifications.ViewModel.FlyoutViewModel;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.Utilities.Enums;
using DailyTracker.Base.Application.Utilities.Operation;
using DailyTracker.Base.Application.Utilities.StringDecoy;
using DailyTracker.Base.Domain.Common.ExpressionsHelpers;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;
using DailyTracker.Domain.Entities.NotificationEntity;

namespace DailyTracker.Presentation.Utilities.Decoys;

internal static class Decoys
{
    public static LoadingItem TestLoadingItemIntermediate = new("Intermediate Loading Item");

    public static BaseOperation TestOperationLoading = new(
        new OperationInformation("Some Operation", false, 0, null, true),
        DecoyCommonServices.DispatcherService,
        _ => Task.CompletedTask,
        _ => Task.CompletedTask)
    {
        LoadingItem = new LoadingItem("Some Loading Operation")
        {

        }
    };

    public static FuncValueConverter<object, object> Checker = new(obj =>
    {
        return obj;
    });
    
    internal static ICommonServices DecoyCommonServices => new CommonServices(null, null, WeakReferenceMessenger.Default, null, null, null);
    internal static DashboardViewModel DecoyDashboardViewModel => new DashboardViewModel(
        DecoyTodoDashboardViewModel,
        DecoyFinanceDashboardViewModel,
        DecoyCommonServices);

    public static NotificationFlyoutViewModel DecoyNotificationFlyoutViewModel = new NotificationFlyoutViewModel(
        DecoyCommonServices, new DecoyNotificationsMonitor(), new DecoyAlertsMonitor());
    
    internal static FinanceDetailsViewModel DecoyFinanceDetailsViewModel => new(DecoyCommonServices);
    internal static TodoDetailsViewModel DecoyTodoDetailsViewModel => new(DecoyCommonServices);
    internal static DecoyAuxillaryViewModel DecoyAuxillaryViewModel => new(DecoyCommonServices);

    internal static TodosDashboardViewModel DecoyTodoDashboardViewModel =>
        new TodosDashboardViewModel(DecoyCommonServices, new DecoyAlertsMonitor())
        {
            PieChartPoints = new ObservableRangedCollection<ChartDataPoint>(
            [
                new ChartDataPoint("Test1", 50),
                new ChartDataPoint("Test2", 500),
                new ChartDataPoint("Test3", 100),
                new ChartDataPoint("Test4", 5),
                new ChartDataPoint("Test5", 350),
            ])
        };
    
    internal static FinancesDashboardViewModel DecoyFinanceDashboardViewModel => new FinancesDashboardViewModel(DecoyCommonServices, new DecoyAlertsMonitor())
    {
        LineChartSeries = new ObservableRangedCollection<ChartLineSeries>(
        [
            new ChartLineSeries("Income", [new ChartDataPoint(new DateTime(2024,1,1),150)],ChartType.Column),
            new ChartLineSeries("Expense", [new ChartDataPoint(new DateTime(2024,1,1),-50)],ChartType.Column),
            new ChartLineSeries("Net", [new ChartDataPoint(new DateTime(2024,1,1),100)],ChartType.Column),
        ])
    };
}

public sealed class DecoyAuxillaryViewModel(ICommonServices commonServices) : BaseAuxillaryViewModel(commonServices, false)
{
    private ObservableRangedCollection<NodeStringDecoy>? _treeNodes;

    public override ObservableRangedCollection<NodeStringDecoy> TreeNodes => _treeNodes ??=
    [
        new NodeStringDecoy(
            "Test Node Without Children",
            clickCommand: new RelayCommand(() => Debug.WriteLine("Test Node Without Children Got Clicked!"))),

        new NodeStringDecoy(
            "Test Node With Children",
            initialChildren:
            [
                new NodeStringDecoy(
                    "Child 1",
                    clickCommand: new RelayCommand(() => Debug.WriteLine("Child 1 Got Clicked!"))),
                new NodeStringDecoy(
                    "Child 2",
                    clickCommand: new RelayCommand(() => Debug.WriteLine("Child 2 Got Clicked!"))),
            ],
            clickCommand: new RelayCommand(() => Debug.WriteLine("Test Node With Children Got Clicked!"))),
    ];
    
    protected override Task UpdateNodeChildren(NodeStringDecoy viewNode, CancellationToken token = default) => Task.CompletedTask;

    protected override bool CanUpdateNodeChildren(NodeStringDecoy viewNode) => false;

    protected override Task OnViewIsRequested(CancellationToken cancellationToken) => Task.CompletedTask;
}

sealed class DecoyAlertsMonitor : IAlertsMonitor
{
    public MonitorData TodosAlertData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

    public MonitorData FinancesAlertData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));
    
    public ValueTask LoadAsync(bool force = false) => ValueTask.CompletedTask;
}

sealed class DecoyNotificationsMonitor : INotificationsMonitor
{
    public MonitorData UpcomingNotificationsData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

    public MonitorData RequiredNotificationsData { get; } = new(
        0,
        null,
        null,
        () => ValueTask.FromResult(0),
        () => ValueTask.FromResult<DateTime?>(null));

    public IAsyncEnumerable<T> GetRequiredNotificationsAs<T>(ExpressionFuncDecoy<NotificationEntity, T> selector,
        CancellationToken cancellationToken = default) => new NotificationEntity[]
        {
            new(),
            new(),
        }.Select<NotificationEntity, T>(selector)
        .ToAsyncEnumerable();

    public IAsyncEnumerable<T> GetUpcomingNotificationsAs<T>(ExpressionFuncDecoy<NotificationEntity, T> selector,
        CancellationToken cancellationToken = default) => new NotificationEntity[]
        {
            new(),
            new(),
        }.Select<NotificationEntity, T>(selector)
        .ToAsyncEnumerable();

    public ValueTask LoadAsync(bool force = false) => ValueTask.CompletedTask;
}