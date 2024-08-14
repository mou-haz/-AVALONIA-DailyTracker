using DailyTracker.Base.Domain.Common.Extensions;

namespace DailyTracker;

public sealed class FinanceTypeToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return char.ConvertFromUtf32(0xE946).ToString();
        }

        return value switch
        {
            _ when value.SafeEquals(FinanceType.Income) => new SolidColorBrush(Colors.Green),
            _ when value.SafeEquals(FinanceType.Expense) => new SolidColorBrush(Colors.IndianRed),
            _ when value.SafeEquals(FinanceType.Transfer) => new SolidColorBrush(Colors.Navy),
            _ => new SolidColorBrush(Colors.Gray)
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}