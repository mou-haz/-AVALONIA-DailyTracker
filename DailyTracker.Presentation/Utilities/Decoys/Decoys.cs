using DailyTracker.Base.Application.Charting.ChartingView.Point;
using DailyTracker.Base.Application.Charting.ChartingView.Series;
using DailyTracker.Base.Application.Services.Common;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.SettingService;
using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.Domain.Entities.Finances;
using DailyTracker.Domain.Entities.Todos;
using DailyTracker.MVVM.Base.Operation;
using DailyTracker.MVVM.Base.ViewModels.Details.ConstructorArgs;
using DailyTracker.MVVM.Base.ViewModels.List.ConstructorArgs;
using DailyTracker.MVVM.Base.ViewModels.List.GridList;
using DailyTracker.MVVM.Dashboard;
using DailyTracker.MVVM.Finances.ViewModels.Details;
using DailyTracker.MVVM.Finances.ViewModels.Details.Args;
using DailyTracker.MVVM.Notifications.ViewModels.Flyout;
using DailyTracker.MVVM.TitleBar;
using DailyTracker.MVVM.Todos.Models.Todos;
using DailyTracker.MVVM.Todos.ViewModels.Details;
using DailyTracker.MVVM.Todos.ViewModels.List;
using MinimalMediator.Abstractions.Mediator;

namespace DailyTracker.Presentation.Utilities.Decoys;

internal static class Decoys
{
    public static LoadingItem TestLoadingItemIntermediate = new("Intermediate Loading Item");

    public static TitlebarViewModel DeocyTitlebarViewModel = new(DecoyCommonServices, new DecoyAlertsMonitor(),
        new DecoyNotificationsMonitor(), null,
        null);

    public static IObservableOperation<IOperationInfo> TestOperationLoading = new MinimalOperation(
        DecoyCommonServices.DispatcherService,
        new MinimalBusyTrackable(),
        "Some Operation",
        _ => Task.CompletedTask)
    {
        // LoadingItem = new LoadingItem("Some Loading Operation")
        // {
        //     Message = "Some Messtaege",
        //     Progress = 0,
        //     Maximum = 0,
        //     CancellationCommand = null
        // }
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
        DecoySettingsService,
        null);
    
    internal static DashboardViewModel DecoyDashboardViewModel => new DashboardViewModel(
        DecoyCommonServices);

    public static NotificationFlyoutViewModel DecoyNotificationFlyoutViewModel = new NotificationFlyoutViewModel(
        DecoyCommonServices, new DecoyNotificationsMonitor(), null);

    internal static FinanceDetailsViewModel DecoyFinanceDetailsViewModel = new(new FinanceDetailsViewModelArgs(
        new DetailsViewModelConstructorArg<FinanceEntity>(DecoyCommonServices, null),
        null,
        null));
    internal static TodoDetailsViewModel DecoyTodoDetailsViewModel = new(new DetailsViewModelConstructorArg<TodoEntity>(DecoyCommonServices, null));
    internal static DecoyAuxillaryViewModel DecoyAuxillaryViewModel = new(DecoyCommonServices);

    /*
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
        */

    internal static IDispatcherService DecoyDispatcher = new MockDispatcherService();
    internal static IDialogService DecoyDialog = new DecoyDialogService();
    internal static INotificationService decoyNotificationService = new DecoyNotifService();
    internal static ILocalSettingsService DecoySettingsService = new TempLocalSettingsService();
    internal static IMediator DecoyMediator = new MockMediator();

    // internal static FinancesDashboardViewModel DecoyFinanceDashboardViewModel = new FinancesDashboardViewModel(DecoyCommonServices, new DecoyAlertsMonitor())
    // {
    //     LineChartSeries = new ObservableRangedCollection<ChartLineSeries>(
    //     [
    //         new ChartLineSeries("Income", [new ChartDataPoint(new DateTime(2024,1,1),150)],ChartType.Column),
    //         new ChartLineSeries("Expense", [new ChartDataPoint(new DateTime(2024,1,1),-50)],ChartType.Column),
    //         new ChartLineSeries("Net", [new ChartDataPoint(new DateTime(2024,1,1),100)],ChartType.Column),
    //     ])
    // };

    internal static DecoyGridListViewModel DecoyGridListViewModel = new(
        new CommonListViewModelArgs<TodoModel, TodoEntity>(
            DecoyCommonServices,
            null,
            new DefaultAsyncIncrementalSource<TodoModel, TodoEntity>(new TodoModelsItemsSource(DecoyMediator), null),
            new DomainEntityFilter<TodoEntity>(null)));
}

public sealed partial class DecoyGridListViewModel : GenericListViewModel<TodoModel, TodoEntity>
{
    public override string ViewName => "DECOY GRIDLIST TEST";

    public DecoyGridListViewModel(ICommonListViewModelArgs<TodoModel, TodoEntity> commonListViewModelArgs)
        : base(commonListViewModelArgs)
    {
        commonListViewModelArgs.ItemsAdapter.ConfigureAdditionalConfig(null);
        Items = new List<TodoModel>()
        {
            new TodoModel()
            {
                Todo = "Test 1",
                Dueto = "Dueto 1",
            },
            
            new TodoModel()
            {
                Todo = "Test 2",
                Dueto = "Dueto 2",
            },
            
            new TodoModel()
            {
                Todo = "Test 3",
                Dueto = "Dueto 3",
            }, 
        };
    }

    [RelayCommand]
    private Task OnFilterLastMonthOnly()
    {
        var now = DateTime.Now;

        ListFilter.UpdateFilter(
        [
            /*new FilterCriteriaItem(
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.DoneDate))!,
                null,
                null,
                now.RoundedToDay().AddMonths(-1),
                null,
                false),

            new FilterCriteriaItem(
                typeof(TodoEntity).GetProperty(nameof(TodoEntity.DoneDate))!,
                null,
                null,
                now,
                FilterItemsConcatenationMethod.And,
                false),*/
        ]);

        return SubmitFilterCommand.TryExecuteAsync();
    }
}