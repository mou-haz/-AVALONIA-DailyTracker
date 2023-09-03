using System.Collections;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;

namespace DailyTracker.Base.Domain;

public static partial class Extensions
{
    public const string GetNullNotValidMsgForProperty = $"يجب إدخال قيمة لهذا الحقل !";
    //public static string GetNullNotValidMsgForProperty(string PropertyName = "هذا الحقل") => $"يجب إدخال قيمة ل'{PropertyName}' !";
    public const string genericDateTimeDBStringFormat = "yyyy-MM-dd HH:mm:ss";
    public const string genericDateTimeViewStringFormat = "yy-MMMM-dd hh:mm tt";
    //public const string genericDateTimeDBStringFormat = "yyyyMMddHHmm";

    public static string Center(this string value, int width) =>
        value.PadLeft((width + value.Length) / 2).PadRight(width);

    public static long GetRandomUniqueLong()
    {
        var bytes = Guid.NewGuid().ToByteArray();
        return BitConverter.ToInt64(bytes, 0);
    }

    public static bool IsFuncThatTakesTwoGenericArgs(this Type type) => type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Func<,>);

    public static List<T> AsList<T>(this IEnumerable<T> source)
    {
        if (source == null) return null;

        if (source is List<T> _list)
            return _list;

        return source.ToList();
    }

    public static bool IsNullOrEmpty<T>(this IEnumerable<T> source) => source is null || !source.Any();
    public static bool IsNullOrEmptyAs<T>(this IEnumerable source) => source is null || !source.Cast<T>().Any();

    public static IEnumerable CastTo(this IEnumerable source, Type targetType)
        => (IEnumerable)typeof(Enumerable)
        .GetMethod(nameof(Enumerable.Cast))
        .MakeGenericMethod(targetType)
        .Invoke(null, new object[] { source });

    public static Action<T> EmptyAction<T>(this Action<T> action) => _ => { };
    public static Action<T> EmptyAction<T>() => _ => { };

    public static ObservableCollection<T> AsObservableCollection<T>(this IEnumerable<T> source)
    {
        if (source == null) return null;

        if (source is ObservableCollection<T> _collection)
            return _collection;

        return new ObservableCollection<T>(source);
    }

    public static async Task<ObservableCollection<T>> AsObservableCollectionAsync<T>(this Task<IEnumerable<T>> asyncSource)
    {
        var source = await asyncSource;
        if (source == null) return null;

        if (source is ObservableCollection<T> _collection)
            return _collection;

        return new ObservableCollection<T>(source);
    }

    public static bool ModifiedStringEqual(this string right, string left)
    {
        return right.Replace("\r\n", "\r") == left.Replace("\r\n", "\r");
    }

    public static string GetAsSqliteConnectionString(this string path, string Datetimeformat = null, bool pooling = true)
    {
        var result = new StringBuilder();
        result.Append($@"Data Source={path};");
        if (Datetimeformat != null)
        {
            result.Append($"DateTimeFormat={Datetimeformat};providerName=\"System.Data.SQLite\";");
        }

        result.Append($"pooling={pooling.ToString()};");

        Debug.WriteLine(result.ToString());
        return result.ToString();
    }

    public static string GetDbPathForSQLiteConnectionString(string _connectionString)
    {
        var connStringParts = _connectionString.Split(';');
        foreach (var part in connStringParts)
        {
            var keyValue = part.Split('=');
            if (keyValue.Length == 2 && keyValue[0].Trim().ToLower() == "data source")
            {
                return keyValue[1].Trim();
            }
        }
        throw new ArgumentException("Not Valid SQLite _connectionString");
    }

    public static T NonNullUpdate<T>(T Source, T Value, bool OverrideUpdate = false)
    {
        return ShouldGetNewValue(Source, Value, OverrideUpdate) ? Value : Source;

        bool ShouldGetNewValue(T Source, T Value, bool OverrideUpdate) => OverrideUpdate
                           || Source is DateTime
                           || Source is DateTime?
                           || (!IsValueDefault(Value)
                           && IsValueDefault(Source));

        bool IsValueDefault(T Value) => 
            Value is null || string.IsNullOrWhiteSpace(Value?.ToString()) || Value.Equals(default(T));
    }

    public static Task GetNonBlockingResult(this Task _task)
    {
        return Task.Run(() => _task);
    }
    public static Task<T> GetNonBlockingResult<T>(this Task<T> _task)
    {
        return Task.Run(() => _task);
    }
    public static Task MonitorCancelTask(this CancellationToken cancellationToken, Action afterCanceled = null)
    {
        return Task.Run(() =>
        {
            while (!cancellationToken.IsCancellationRequested)
            {

            }

            if (afterCanceled != null)
                afterCanceled();

            cancellationToken.ThrowIfCancellationRequested();
        });
    }

    public static T GetCopy<T>(this T dbConnection) where T : IDbConnection, new()
    {
        return new T() { ConnectionString = dbConnection.ConnectionString };
    }

    public static string GetFullPath(this string FileName) => $"{AppDomain.CurrentDomain.BaseDirectory}{FileName}";
    public static double Cast(this decimal Value) => (double)Value;
    
    //[Projectable]
    public static bool IsBetween(this DateTime? dt, DateTime from, DateTime to) => dt.HasValue && dt.Value >= from && dt.Value <= to;
    
    //[Projectable]
    public static bool IsBetween(this DateTime dt, DateTime from, DateTime to) => dt >= from && dt <= to;
    
    public static int SafeCount<T>(this IList<T> list) => list?.Count ?? 0;
    public static int SafeCount<T>(this ICollection<T> collection) => collection?.Count ?? 0;
    public static bool SafeEquals(this object obj, object toCompare) => obj == null ? toCompare == null : obj.Equals(toCompare);
    public static int SafeCount<T>(this IEnumerable<T> collection) => collection?.Count() ?? 0;

    // when storing datetime in db anything after second is neglected , so there may be upto second difference
    public static bool NearlyEquals(this DateTime dateTime, DateTime toCompare) 
        => Math.Abs((dateTime - toCompare).TotalSeconds) <= 1;
    public static bool NearlyEquals(this DateTime? dateTime, DateTime? toCompare)
        => (dateTime is null || toCompare is null)
        ? dateTime == toCompare
        : Math.Abs((dateTime.Value - toCompare.Value).TotalSeconds) <= 1;

    public static bool HaveSimilarItems<T>(this IEnumerable<T> _items, IEnumerable<T> toCompare)
    {
        if (_items is null)
        {
            return toCompare is null;
        }

        if (toCompare is null)
        {
            return _items is null;
        }

        return _items.All(_ => toCompare.Any(_toCompare => _toCompare.Equals(_))) 
            && toCompare.All(_ => _items.Any(_item => _item.Equals(_)));
    }

    public static string NullString(this object value)
    {
        if (value is null)
            return "";
        else
            return value.ToString();
    }
    public static T GetDistinct<T>(this IEnumerable<T> collection) where T : new()
    {
        T distinct = new T();

        if (collection.SafeCount() == 0) return distinct;

        foreach (var property in distinct.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.SetProperty | BindingFlags.DeclaredOnly))
        {
            if (property.SetMethod == null) continue;

            IEnumerable<object> distincts;
            var NonNulls = collection.Where(item => property.GetValue(item) != null);

            if (NonNulls.Count() == 0)
                property.SetValue(distinct, null);

            else
            {
                if (property.PropertyType == typeof(DateTime) || (property.PropertyType == typeof(DateTime?)))
                {
                    IEnumerable<DateTime?> dateTime = NonNulls.Select(item => item.GetType().GetProperty(property.Name).GetValue(item) as DateTime?);
                    DateTime result = DateTime.Now;

                    var years = dateTime.Select(value => value.Value.Year).Distinct();
                    var Year = result.Year;
                    if (years.Count() == 1) Year = years.First();

                    var months = dateTime.Select(value => value.Value.Month).Distinct();
                    var Month = result.Month;
                    if (months.Count() == 1) Month = months.First();

                    var days = dateTime.Select(value => value.Value.Day).Distinct();
                    var Day = result.Day;
                    if (days.Count() == 1) Day = days.First();

                    var hours = dateTime.Select(value => value.Value.Hour).Distinct();
                    var Hour = result.Hour;
                    if (hours.Count() == 1) Hour = hours.First();

                    var minutes = dateTime.Select(value => value.Value.Minute).Distinct();
                    var Minute = result.Minute;
                    if (minutes.Count() == 1) Minute = minutes.First();

                    property.SetValue(distinct, new DateTime(Year, Month, Day, Hour, Minute, 0));
                }
                else
                {
                    distincts = collection.Select(item => property.GetValue(item)).Distinct();

                    if (property.SetMethod != null)
                    {
                        if (distincts.Count() == 1)
                            property.SetValue(distinct, distincts.First());
                        else
                            property.SetValue(distinct, null, null);
                    }
                }
            }
        }
        return distinct;
    }

    public static object[] GetObjectsArray(this IList list) => list.Cast<object>().ToArray();
    public static object[] As(this IList list) => list.Cast<object>().ToArray();
    public static bool IsPropertyEnumerable(this PropertyInfo property) =>
        property.PropertyType != typeof(string) && typeof(IEnumerable).IsAssignableFrom(property.PropertyType);

    public static bool GreaterThan(this string leftSide, string rightSide)
    {
        return leftSide.CompareTo(rightSide) > 0;
    }

    public static bool LessThan(this string leftSide, string rightSide)
    {
        return leftSide.CompareTo(rightSide) < 0;
    }

    //[Projectable]
    //public static double DatesDifferenceInYears(this DateTime From, DateTime To) =>
    //    Math.Abs(To.Year - From.Year) - ((To.Month - From.Month) / 12);

    //[Projectable]
    //public static double DatesDifferenceInMonths(this DateTime From, DateTime To) => From.Subtract(To).TotalDays;

    //[Projectable]
    //public static double DatesDifferenceInWeeks(this DateTime From, DateTime To) => From.DatesDifferenceInDays(To) / 7;

    public static double DatesDifferenceInDays(this DateTime From, DateTime To) => From.Subtract(To).TotalDays;

    public static double DateDifferenceInDaysFromNow(this DateTime To) => DatesDifferenceInDays(DateTime.Now, To);

    [Projectable]
    public static int GetYearsDifference(this DateTime To, DateTime From) => 
        To > From 
        ? To.Year - From.Year + (IsMonthBigger(To, From) ? 1 : 0) 
        : From.Year - To.Year + (IsMonthBigger(From, To) ? 1 : 0);

    [Projectable]
    public static int GetMonthsDifference(this DateTime To, DateTime From) =>
        To > From ? (To.Year - From.Year) * 12 + To.Month - From.Month + (IsDayBigger(To, From) ? 1 : 0) :
        (From.Year - To.Year) * 12 + From.Month - To.Month + (IsDayBigger(From, To) ? 1 : 0);

    [Projectable]
    public static int GetWeeksDifference(this DateTime To, DateTime From) =>
        To > From ? (int)Math.Ceiling((double)(To.Ticks - From.Ticks) / (TimeSpan.TicksPerDay * 7))
            : (int)Math.Ceiling((double)(From.Ticks - To.Ticks) / (TimeSpan.TicksPerDay * 7));

    [Projectable]
    public static bool IsMonthBigger(this DateTime To, DateTime From) => 
        To.Month > From.Month ? true : To.Month == From.Month && IsDayBigger(To, From);

    [Projectable]
    public static bool IsDayBigger(this DateTime To, DateTime From) =>
        To.Day > From.Day ? true : To.Day == From.Day && IsHourBigger(To, From);

    [Projectable]
    public static bool IsHourBigger(this DateTime To, DateTime From) => To.Hour > From.Hour;

    public static double SQLiteJulianDay(this DateTime toCompare)
    {
        return DatesDifferenceInDays(toCompare, new DateTime(1, 1, 1, 0, 0, 0));
    }

    public static int DateWeek(this DateTime datetime)
    {
        //return (int)(new TimeSpan(datetime.Ticks / 7).TotalDays);
        return (int)(new TimeSpan(datetime.Ticks).TotalDays / 7);
    }
    public static DateTime DateWeekStart(this DateTime value)
        => value.AddDays(-(int)value.DayOfWeek);
    public static bool AreInSameWeek(this DateTime date1, DateTime date2)
        => date1.DateWeekStart() == date2.DateWeekStart();

    public static bool CombineAndBool(this bool left, params bool[] right)
    {
        if (right.Length > 1)
        {
            return right.Aggregate((Rleft, Rright) => Rleft.CombineAndBool(Rright));
        }

        else
        {
            return left &&
                right.FirstOrDefault()
                ? right.First()
                : true;
        }
    }

    public static Type GetUnderlyingType(this MemberInfo member)
    {
        switch (member.MemberType)
        {
            case MemberTypes.Event:
                return ((EventInfo)member).EventHandlerType;
            case MemberTypes.Field:
                return ((FieldInfo)member).FieldType;
            case MemberTypes.Method:
                return ((MethodInfo)member).ReturnType;
            case MemberTypes.Property:
                return ((PropertyInfo)member).PropertyType;
            default:
                throw new NotImplementedException();
        }
    }

    public static double DbAggregateGroupCountFunc(this string data)
    {
        return 0;
    }
    public static double DbAggregateGroupSumFunc(this double data)
    {
        return 0;
    }

    public static string DbDatetimeSegmentFromFormat(this DateTime data, string format)
    {
        return "";
    }
    public static string NullableDbDatetimeSegmentFromFormat(this DateTime? data, string format)
    {
        return "";
    }

    public static string DbDatetimePercisionFunc(this DateTime data, DateTimePercision percision)
    {
        return "";
    }

    public static int Ceil(this double value)
    {
        return (int)Math.Ceiling(value);
    }
    public static int Floor(this double value)
    {
        return (int)Math.Floor(value);
    }

    private static readonly HashSet<Type> NumericTypes = new()
    {
        typeof(int),
        typeof(uint),
        typeof(double),
        typeof(decimal),
        typeof(sbyte),
        typeof(byte),
        typeof(short),
        typeof(ushort),
        typeof(long),
        typeof(ulong),
        typeof(float),
    };

    public static bool TryGetAsType(this object ToConvert,Type conversionType,out object Output)
    {
        try
        {
            if (conversionType.IsGenericType && conversionType.GetGenericTypeDefinition().Equals(typeof(Nullable<>)))
            {
                if (ToConvert is null)
                {
                    Output = null;
                    return true;
                }

                conversionType = Nullable.GetUnderlyingType(conversionType);
            }

            Output = Convert.ChangeType(ToConvert, conversionType);
            return true;
        }
        catch (Exception)
        {
            Output = null;
            return false;
        }
    }

    public static bool IsTypeOrNullableType<TType>(this Type toCheckType) => toCheckType.IsTypeOrNullableType(typeof(TType));

    public static bool IsTypeOrNullableType(this Type toCheckType,Type Type)
    {
        return toCheckType == Type ||
               Nullable.GetUnderlyingType(toCheckType) == Type;
    }

    public static bool IsDerivedFromType<TType>(this Type toCheckType) => toCheckType.IsDerivedFromType(typeof(TType));

    public static bool IsDerivedFromType(this Type toCheckType, Type Type)
    {
        return toCheckType.IsAssignableTo(Type) ||
               (Nullable.GetUnderlyingType(toCheckType)?.IsAssignableTo(Type) ?? false);
    }

    public static bool IsNumericType(this Type type)
    {
        return NumericTypes.Contains(type) ||
               NumericTypes.Contains(Nullable.GetUnderlyingType(type));
    }

    public static bool CanAcceptNull(this Type type)
    {
        //CHAT GPT
        // Check if the type is a value type
        if (!type.IsValueType)
        {
            // The type is a reference type, so it can accept null
            return true;
        }

        // Get the underlying type of a nullable value type
        var underlyingType = Nullable.GetUnderlyingType(type);
        if (underlyingType != null)
        {
            // The type is a nullable value type, so it can accept null
            return true;
        }
        // The type is a non-nullable value type, so it cannot accept null
        return false;
    }

    public static MethodInfo GetStringMethod(string methodName)
    {
        var t = typeof(string).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(_ => _.Name == methodName &&
             _.GetParameters().Count() == 1 && 
             _.GetParameters().First().ParameterType == typeof(string))
            .FirstOrDefault();

        return t;
            //typeof(string)
            //.GetMethod(
            //    methodName,
            //    BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
            //    new[] { typeof(string) });
    }

    public static MethodInfo GetDatetimeMethod(string methodName)
    {
        var t = typeof(DateTime).GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy)
            .Where(_ => _.Name == methodName &&
             _.GetParameters().Count() == 1 &&
             _.GetParameters().First().ParameterType == typeof(DateTime))
            .FirstOrDefault();

        return t;
    }

    public static string GetExceptionDescription(this Exception exception) => $"{exception.Message} \r\n {exception}";

    #region EnumExtensions
    public static string GetDisplayName(this Enum enumValue)
    {
        string displayName;
        displayName = enumValue.GetType()
            .GetMember(enumValue.ToString())
            .FirstOrDefault()
            .GetCustomAttribute<DisplayAttribute>()?
            .GetName();
        if (string.IsNullOrEmpty(displayName))
        {
            displayName = enumValue.ToString();
        }

        return displayName;
    }
    public static T GetValueFromName<T>(string name)
    {
        var type = typeof(T);
        if (!type.IsEnum)
        {
            throw new InvalidOperationException();
        }

        foreach (var field in type.GetFields())
        {
            if (Attribute.GetCustomAttribute(field, typeof(DisplayAttribute)) is DisplayAttribute attribute)
            {
                if (attribute.Name == name)
                {
                    return (T)field.GetValue(null);
                }
            }
            else
            {
                if (field.Name == name)
                {
                    return (T)field.GetValue(null);
                }
            }
        }
        throw new ArgumentOutOfRangeException(nameof(name));
    }
    public static Enum GetValueFromName(Enum type, string name) =>
        type.GetType().GetEnumValues().OfType<Enum>().Where(eNum => eNum.GetDisplayName() == name).FirstOrDefault();

    #endregion
}