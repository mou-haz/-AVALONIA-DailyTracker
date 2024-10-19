namespace DailyTracker.Controls;

public class CustomTreeDataGridElementFactory : TreeDataGridElementFactory
{
    private static CustomTreeDataGridElementFactory? _instance;
    public static CustomTreeDataGridElementFactory Instance => _instance ??= new();

    protected override Control CreateElement(object? data) => data switch
    {
        DateTimeCell => new TreeDataGridDateTimeCell(),
        NumericCell => new TreeDataGridNumericCell(),
        AutoCompleteCell => new TreeDataGridAutoCompleteCell(),
        IndicatorCell => new TreeDataGridIndicatorCell(),
        _ => base.CreateElement(data)
    };

    protected override string GetDataRecycleKey(object? data) => data switch
    {
        DateTimeCell => typeof(TreeDataGridDateTimeCell).FullName!,
        NumericCell => typeof(TreeDataGridNumericCell).FullName!,
        AutoCompleteCell => typeof(TreeDataGridAutoCompleteCell).FullName!,
        IndicatorCell => typeof(TreeDataGridIndicatorCell).FullName!,
        _ => base.GetDataRecycleKey(data)
    };
}