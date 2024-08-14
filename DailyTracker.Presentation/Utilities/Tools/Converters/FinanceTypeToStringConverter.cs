using DailyTracker.Base.Domain.Common.Extensions;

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
            _ when value.SafeEquals(FinanceType.Income) => char.ConvertFromUtf32(0xE946).ToString(),
            _ when value.SafeEquals(FinanceType.Expense) => char.ConvertFromUtf32(0xEB90).ToString(),
            _ when value.SafeEquals(FinanceType.Transfer) => char.ConvertFromUtf32(0xE814).ToString(),
            _ => char.ConvertFromUtf32(0xE946).ToString()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}