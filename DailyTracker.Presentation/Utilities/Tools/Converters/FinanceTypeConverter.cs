using DailyTracker.Base.Domain.Common.Extensions.ObjectExtensions;
using DailyTracker.Base.Domain.Enums.FinanceType;

namespace DailyTracker;

public sealed class FinanceTypeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (targetType == typeof(string))
        {
            return value switch
            {
                var e when e.NullableEquals(FinanceType.Income) => char.ConvertFromUtf32(0xE946).ToString(),
                var e when e.NullableEquals(FinanceType.Expense) => char.ConvertFromUtf32(0xEB90).ToString(),
                var e when e.NullableEquals(FinanceType.Transfer) => char.ConvertFromUtf32(0xE814).ToString(),
                _ => char.ConvertFromUtf32(0xE946).ToString()
            };
        }

        if (targetType == typeof(Brush))
        {
            return value switch
            {
                var e when e.NullableEquals(FinanceType.Income) => new SolidColorBrush(Colors.Green),
                var e when e.NullableEquals(FinanceType.Expense) => new SolidColorBrush(Colors.IndianRed),
                var e when e.NullableEquals(FinanceType.Transfer) => new SolidColorBrush(Colors.Navy),
                _ => new SolidColorBrush(Colors.Gray)
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
