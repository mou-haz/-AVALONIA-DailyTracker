using System;

namespace DailyTracker;

public sealed class NonEmptyListConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        try
        {
            if (value is null)
            {
                return false;
            }

            if (value is ICollection _collection)
            {
                return _collection.Count > 0;
            }

            if (value is IEnumerable _enumerable)
            {
                return _enumerable.Cast<object>().Any();
            }

            if (double.TryParse(value.ToString(), out var result))
            {
                return result > 0;
            }

            return false;
        }
        catch (Exception)
        {
            //Debug.WriteLine(ex.GetExceptionDescription());
            return false;
        }
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
