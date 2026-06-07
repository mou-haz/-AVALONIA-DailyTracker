using DailyTracker.SharedUI;

namespace DailyTracker;

public static class StaticHelpers
{
    public static readonly FuncMultiValueConverter<bool, bool> AllFalseConverter =
        new(value => !value.Any(boolVal => boolVal));

    public static readonly FuncMultiValueConverter<object, object> IfReturnElseConverter = new(value =>
    {
        var valueArray = value.AsArray();
        return valueArray.Length < 3 ? value : valueArray[0] is true ? valueArray[1] : valueArray[2];
    });

    public static readonly IMultiValueConverter IsMatchConverter =
        new FuncMultiValueConverter<object?, bool>(values =>
            values is [string text, string search, StringComparison comparison] && text.Contains(search, comparison));

    public static readonly IMultiValueConverter FormatConverter =
        new FuncMultiValueConverter<object?, string>(values => values switch
        {
            [string text, var args]=> string.Format(text, args),
            _ => string.Empty
        });

    public static readonly IMultiValueConverter IsRefEqualConverter =
        new FuncMultiValueConverter<object?, bool>(values =>
            values is [{ } firstArg, { } secondArg] && ReferenceEquals(firstArg, secondArg));

    public static readonly FuncValueConverter<double, bool> GreaterThanZeroConverter =
        new FuncValueConverter<double, bool>(value => value > 0);

    public static readonly FuncValueConverter<string, bool> EmptyStringConverter =
        new(string.IsNullOrWhiteSpace);

    public static readonly FuncValueConverter<string, bool> NonEmptyStringConverter =
        new(value => !string.IsNullOrWhiteSpace(value));

    public static readonly FuncValueConverter<object, object> DebugConverter = new(value => value);
    
    public static readonly FuncValueConverter<int, string> GetIndexForTreeDataGrid = new(args => (args + 1).ToString());

    public static readonly FuncValueConverter<double, Stretch> ShouldTitlebarViewboxStretchForWidth = new(result =>
        result switch
        {
            < 700 => Stretch.Uniform,
            _ => Stretch.None
        });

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