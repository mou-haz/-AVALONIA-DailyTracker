using DailyTracker.Application.Dashboard;
using DailyTracker.Application.Dashboard.FinancesDashboard.FinanceDashboardUseCases;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Base.Application.UtilityRecords.Enums;
using DailyTracker.Base.Domain.Common.ObservableRangedCollection;

namespace DailyTracker.Presentation.Utilities.Decoys;

internal static class Decoys
{
    internal static ICommonServices DecoyCommonServices = new CommonServices(null, null, null, null,null);
    internal static DashboardViewModel DecoyDashboardViewModel = new DashboardViewModel(
        DecoyTodoDashboardViewModel,
        DecoyFinanceDashboardViewModel,
        DecoyCommonServices);
    
    internal static FinanceDetailsViewModel DecoyFinanceDetailsViewModel = new FinanceDetailsViewModel(DecoyCommonServices);
    
    internal static TodosDashboardViewModel DecoyTodoDashboardViewModel =
        new TodosDashboardViewModel(DecoyCommonServices)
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
    
    internal static FinancesDashboardViewModel DecoyFinanceDashboardViewModel = new FinancesDashboardViewModel(DecoyCommonServices)
    {
        LineChartSeries = new ObservableRangedCollection<ChartLineSeries>(
        [
            new ChartLineSeries("Income", [new ChartDataPoint(new DateTime(2024,1,1),150)],ChartType.Column),
            new ChartLineSeries("Expense", [new ChartDataPoint(new DateTime(2024,1,1),-50)],ChartType.Column),
            new ChartLineSeries("Net", [new ChartDataPoint(new DateTime(2024,1,1),100)],ChartType.Column),
        ])
    };
}