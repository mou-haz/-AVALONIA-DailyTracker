using DailyTracker.Base.Domain.Common.Extensions.ObjectExtensions;
using DailyTracker.Base.Domain.Enums.FinanceType;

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
            _ when value.NullableEquals(FinanceType.Income) => new SolidColorBrush(Colors.Green),
            _ when value.NullableEquals(FinanceType.Expense) => new SolidColorBrush(Colors.IndianRed),
            _ when value.NullableEquals(FinanceType.Transfer) => new SolidColorBrush(Colors.Navy),
            _ => new SolidColorBrush(Colors.Gray)
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}