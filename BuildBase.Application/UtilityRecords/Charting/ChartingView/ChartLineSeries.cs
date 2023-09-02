namespace DailyTracker.Base.Application.ViewModels;

public interface IChartTypeItem
{
    ChartType ChartType { get; }
}

public sealed record ChartLineSeries(string DisplayName,
                                     ObservableCollection<ChartDataPoint> Points,
                                     ChartType ChartType) : IChartTypeItem;

//public sealed partial class ChartLineSeries : ObservableObject, IChartTypeItem
//{
//    [ObservableProperty]
//    private string displayName;

//    [ObservableProperty]
//    private ObservableCollection<ChartDataPoint> points;

//    [ObservableProperty]
//    private ChartType chartType;
//}