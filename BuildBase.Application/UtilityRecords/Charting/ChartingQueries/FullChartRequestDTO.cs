namespace DailyTracker.Base.Application;

public sealed record FullChartRequestDTO(
    object GroupProperty,
    double SortProperty,
    object XAxisCompare);
