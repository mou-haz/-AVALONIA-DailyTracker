using System.Diagnostics;

namespace DailyTracker.Base.Domain;
public static class DbFunctionsExtensions
{
    public static DateTime? NullableDatetimeGetter(int? Year,int? Month,int? Day,int? Hour,int? Minute,int? Second)
    {
        if (/*Year is null && */Month is null && Day is null && Hour is null && Minute is null && Second is null)
        {
            return null;
        }

        return new DateTime(
            Year ?? DateTime.Now.Year,
            Month ?? DateTime.Now.Month,
            Day ?? DateTime.Now.Day,
            Hour ?? DateTime.Now.Hour,
            Minute ?? DateTime.Now.Minute,
            Second ?? DateTime.Now.Second);
    }

    public static MethodInfo GetSingleDistincMethodForType(Type type)
    {
        if (_typeDistincMethodDictionary.TryGetValue(type, out var methodName))
        {
            return typeof(DbFunctionsExtensions).GetMethod(methodName);
        }

        Debug.WriteLine($"WARNING :: {type.Name} is not defined for generic model service");
        return null;
    }

    public static bool CanGetDistinctForType(this Type type) => _typeDistincMethodDictionary.TryGetValue(type, out _);

    private static readonly IReadOnlyDictionary<Type, string> _typeDistincMethodDictionary = new Dictionary<Type, string>()
    {
        { typeof(long),nameof(GetSingleLongDistinct) },
        { typeof(long?),nameof(GetSingleNullableLongDistinct) },
        { typeof(int),nameof(GetSingleIntDistinct) },
        { typeof(int?),nameof(GetSingleNullableIntDistinct) },
        { typeof(string),nameof(GetSingleStringDistinct) },
        { typeof(DateTime),nameof(GetSingleDatetimeDistinct) },
        { typeof(DateTime?),nameof(GetSingleDatetimeDistinct) },
        { typeof(double),nameof(GetSingleDoubleDistinct) },
        { typeof(bool),nameof(GetSingleBoolDistinct) },
        { typeof(bool?),nameof(GetSingleBoolDistinct) },
        { typeof(FinanceType),nameof(GetSingleFinanceTypeDistinct) },
        { typeof(NotificationFrequency),nameof(GetSingleNotifFrequencyDistinct) },
        { typeof(NotificationRepeat),nameof(GetSingleNotifRepeatDistinct) },
        { typeof(ProcessOutput),nameof(GetSingleProcessOutputDistinct) },
    };

    public static long GetSingleLongDistinct(this long obj, long defaultValue = 0L) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static long? GetSingleNullableLongDistinct(this long? obj, long? defaultValue = null) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static string GetSingleStringDistinct(this string obj, string defaultValue = "") => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static DateTime GetSingleDatetimeDistinct(this DateTime? obj, DateTime? defaultValue = null) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static int? GetSingleNullableIntDistinct(this int? obj, int? defaultValue = 0) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static int GetSingleIntDistinct(this int obj, int defaultValue = 0) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static double GetSingleDoubleDistinct(this double obj, double defaultValue = 0) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static bool GetSingleBoolDistinct(this bool? obj, bool defaultValue = false) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static FinanceType GetSingleFinanceTypeDistinct(this FinanceType obj, FinanceType defaultValue = default) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static NotificationFrequency GetSingleNotifFrequencyDistinct(this NotificationFrequency obj, NotificationFrequency defaultValue = default) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static NotificationRepeat GetSingleNotifRepeatDistinct(this NotificationRepeat obj, NotificationRepeat defaultValue = default) => throw new NotImplementedException("this method is for use only inside Sql queries");
    public static ProcessOutput GetSingleProcessOutputDistinct(this ProcessOutput obj, ProcessOutput defaultValue = default) => throw new NotImplementedException("this method is for use only inside Sql queries");

}
