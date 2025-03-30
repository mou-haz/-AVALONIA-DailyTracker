using DailyTracker.Base.Domain.Common.Extensions.ObjectExtensions;
using DailyTracker.Base.Domain.Enums.FinanceType;

namespace DailyTracker;

public sealed class FinanceTypeToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is null)
        {
            return char.ConvertFromUtf32(0xE946).ToString();
        }

        return value switch
        {
            _ when value.NullableEquals(FinanceType.Income) => char.ConvertFromUtf32(0xE946).ToString(),
            _ when value.NullableEquals(FinanceType.Expense) => char.ConvertFromUtf32(0xEB90).ToString(),
            _ when value.NullableEquals(FinanceType.Transfer) => char.ConvertFromUtf32(0xE814).ToString(),
            _ => char.ConvertFromUtf32(0xE946).ToString()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}