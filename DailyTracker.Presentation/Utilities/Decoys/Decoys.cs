using System.Text;
using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.FinancesDashboard;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Finances.ViewModels.DetailsViewModel;
using DailyTracker.Application.Notifications.ViewModel.FlyoutViewModel;
using DailyTracker.Application.TitleBar;
using DailyTracker.Application.Todos.ViewModels.DetailsViewModel;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.Services.NotificationService;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.Utilities.Enums;
using DailyTracker.Base.Application.Utilities.Operation;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;
using MinimalMediator.Abstractions.Mediator;

namespace DailyTracker.Presentation.Utilities.Decoys;

internal static class Decoys
{
    public static LoadingItem TestLoadingItemIntermediate = new("Intermediate Loading Item");
    public static TitlebarViewModel DeocyTitlebarViewModel = new(DecoyCommonServices, new DecoyAlertsMonitor(), new DecoyNotificationsMonitor());

    public static BaseOperation TestOperationLoading = new(
        new OperationInformation("Some Operation", false, 0, null, true),
        DecoyCommonServices.DispatcherService,
        _ => Task.CompletedTask,
        _ => Task.CompletedTask)
    {
        LoadingItem = new LoadingItem("Some Loading Operation")
        {
            Message = "Some Messtaege",
            Progress = 0,
            Maximum = 0,
            CancellationCommand = null
        }
    };

    public static FuncValueConverter<object, object> Checker = new(obj =>
    {
        return obj;
    });
    
    internal static ICommonServices DecoyCommonServices = new CommonServices(
        DecoyDispatcher, 
        DecoyDialog,
        WeakReferenceMessenger.Default,
        DecoyMediator, 
        decoyNotificationService, 
        DecoySettingsService);
    
    internal static DashboardViewModel DecoyDashboardViewModel => new DashboardViewModel(
        DecoyTodoDashboardViewModel,
        DecoyFinanceDashboardViewModel,
        DecoyCommonServices);

    public static NotificationFlyoutViewModel DecoyNotificationFlyoutViewModel = new NotificationFlyoutViewModel(
        DecoyCommonServices, new DecoyNotificationsMonitor(), new DecoyAlertsMonitor());
    
    internal static FinanceDetailsViewModel DecoyFinanceDetailsViewModel = new(DecoyCommonServices);
    internal static TodoDetailsViewModel DecoyTodoDetailsViewModel = new(DecoyCommonServices);
    internal static DecoyAuxillaryViewModel DecoyAuxillaryViewModel = new(DecoyCommonServices);

    internal static TodosDashboardViewModel DecoyTodoDashboardViewModel =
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

    internal static IDispatcherService DecoyDispatcher = new MockDispatcherService();
    internal static IDialogService DecoyDialog = new DecoyDialogService();
    internal static INotificationService decoyNotificationService = new DecoyNotifService();
    internal static ILocalSettingsService DecoySettingsService = new TempLocalSettingsService();
    internal static IMediator DecoyMediator = new MockMediator();

    internal static FinancesDashboardViewModel DecoyFinanceDashboardViewModel = new FinancesDashboardViewModel(DecoyCommonServices, new DecoyAlertsMonitor())
    {
        LineChartSeries = new ObservableRangedCollection<ChartLineSeries>(
        [
            new ChartLineSeries("Income", [new ChartDataPoint(new DateTime(2024,1,1),150)],ChartType.Column),
            new ChartLineSeries("Expense", [new ChartDataPoint(new DateTime(2024,1,1),-50)],ChartType.Column),
            new ChartLineSeries("Net", [new ChartDataPoint(new DateTime(2024,1,1),100)],ChartType.Column),
        ])
    };
}