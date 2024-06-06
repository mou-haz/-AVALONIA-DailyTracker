//namespace DailyTracker;

//internal sealed class PercisionToIntervalConverter : IValueConverter
//{
//    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
//    {
//        if (value is DateTimePercision percision)
//        {
//            return percision switch
//            {
//                DateTimePercision.Exact => DateTimeIntervalType.Seconds,
//                DateTimePercision.Hour => DateTimeIntervalType.Hours,
//                DateTimePercision.Day => DateTimeIntervalType.Days,
//                DateTimePercision.Week => DateTimeIntervalType.Auto,
//                DateTimePercision.Month => DateTimeIntervalType.Months,
//                DateTimePercision.Year => DateTimeIntervalType.Years,
//                _ => DateTimeIntervalType.Auto
//            };
//        }
//        else
//        {
//            return value;
//        }
//    }

//    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
//    {
//        if (value is DateTimeIntervalType interval)
//        {
//            return interval switch
//            {
//                DateTimeIntervalType.Seconds => DateTimePercision.Exact,
//                DateTimeIntervalType.Hours => DateTimePercision.Hour,
//                DateTimeIntervalType.Days => DateTimePercision.Day,
//                DateTimeIntervalType.Months => DateTimePercision.Month,
//                DateTimeIntervalType.Years => DateTimePercision.Year,
//                _ => DateTimePercision.Week
//            };
//        }
//        else
//        {
//            return value;
//        }
//    }
//}
