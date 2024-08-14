using DailyTracker.Base.Domain.Common.Extensions;

namespace DailyTracker;
internal sealed class CompletionStateToBrushConverter : IValueConverter
{
    private readonly SolidColorBrush CompletedColor = new(Colors.ForestGreen);
    private readonly SolidColorBrush WarningColor = new(Colors.Gold);
    private readonly SolidColorBrush RequiredColor = new(Colors.IndianRed);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not CompletionState state)
        {
            return null;
        }

        return state switch
        {
            var e when e.SafeEquals(CompletionState.CompletedDone) => CompletedColor,
            var e when e.SafeEquals(CompletionState.NotCompletedNotDone) => RequiredColor,
            _ => WarningColor
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}