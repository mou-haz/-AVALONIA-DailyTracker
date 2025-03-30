using DailyTracker.Base.Domain.Entities.BaseEntity;

namespace DailyTracker;

public static class StaticHelpers
{
    public static readonly FuncValueConverter<ModelValidationResult, Brush> ValidationResultBrush = new(result =>
        result switch
        {
            ModelValidationResult.Valid => new SolidColorBrush(Colors.LightGreen),
            ModelValidationResult.NotValid => new SolidColorBrush(Colors.IndianRed),
            _ => new SolidColorBrush(Colors.LightGray)
        });

    public static readonly FuncMultiValueConverter<object, string> GetIndexForRow = new(args =>
    {
        var argArray = args.AsArray();

        if (argArray.Length < 1 || argArray[0] is not TreeDataGridRow row)
        {
            return "-1";
        }

        return (row.RowIndex + 1).ToString();
    });
}