namespace DailyTracker.Application.ViewModels;

//TODO:
//Camparsion view for charts
public sealed partial class GenericChartFlyoutViewModel<TModel, TEntity> :
    ChartFlyoutViewModelBase
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    public GenericChartFlyoutViewModel(ICommonServices commonServices)
        : base(commonServices, typeof(TEntity)) { ChartFilter = new(_mediator);}

    public override DomainEntityFilter<TEntity> ChartFilter { get; }

    private string FormatObject(object toFormat)
    {
        if (toFormat is DateTime dateTime)
        {
            return dateTime.ToString(GetDisplayPercisionStringFormat);
        }
        else if (toFormat.GetType().IsNumericType())
        {
            if (Rounding > 0)
            {
                var numeric = Math.Floor(Convert.ToDouble(toFormat) / Math.Pow(10, Rounding));
                return $"{numeric * Math.Pow(10, Rounding)} : {(numeric + 1) * Math.Pow(10, Rounding)}";
            }
            else
            {
                return toFormat.ToString();
            }
        }
        else
        {
            return toFormat.ToString();
        }
    }

    private Expression GetAdjustedForGroupingMemberExpress(MemberExpression originalExpression)
    {
        var memberType = originalExpression.Member.GetUnderlyingType();
        if (memberType == typeof(DateTime))
        {
            var DatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.DbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { memberType, typeof(string) });

            return Expression.Call(
                null,
                DatetimeSegmentMethod,
                originalExpression,
                Expression.Constant(DbDatetimeSegment, typeof(string)));
        }
        else if (memberType == typeof(DateTime?))
        {
            var DatetimeSegmentMethod =
                typeof(Extensions)
                .GetMethod(nameof(Extensions.NullableDbDatetimeSegmentFromFormat),
                BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy,
                new[] { memberType, typeof(string) });

            return Expression.Call(
                null,
                DatetimeSegmentMethod,
                originalExpression,
                Expression.Constant(DbDatetimeSegment, typeof(string)));
        }
        else if (memberType.IsNumericType())
        {
            return Expression.Divide(originalExpression, Expression.Constant(Math.Pow(10, Rounding), typeof(double))).ToReturnType(typeof(int));
        }
        else
        {
            return originalExpression;
        }
    }

    private Expression GetAdjustedForDisplayMemberExpress(Expression originalExpression, Type MemberType)
    {
        if (MemberType == typeof(DateTime))
        {
            return GetDateTimeExpressionForPercision(originalExpression);
        }
        else if (MemberType == typeof(DateTime?))
        {
            var nullableValueProperty = Expression.Property(originalExpression, nameof(Nullable<DateTime>.Value));

            return
                Expression.Condition(
                    Expression.Property(originalExpression, nameof(Nullable<DateTime>.HasValue)),
                    GetDateTimeExpressionForPercision(nullableValueProperty).ToReturnType<DateTime?>(),
                    originalExpression);
        }
        /* if (MemberType == typeof(DateTime))
         {
             return Expression.Call(
                 originalExpression,
                 nameof(DateTime.ToString),
                 null,
                 Expression.Constant(GetDisplayPercisionStringFormat, typeof(string)));
         }
         else if (MemberType == typeof(DateTime?))
         {
             return
                 Expression.Condition(
                     Expression.Property(originalExpression, nameof(Nullable<DateTime>.HasValue)),
                     Expression.Call(
                         Expression.Property(originalExpression, nameof(Nullable<DateTime>.Value)),
                         nameof(DateTime.ToString),
                         null,
                         Expression.Constant(GetDisplayPercisionStringFormat, typeof(string))),
                     Expression.Constant("بدون تاريخ"));
         }
         else*/
        else if (Rounding > 0 && MemberType.IsNumericType())
        {
            var _rounding = Expression.Constant(Math.Pow(10, Rounding));
            var numericExpression =
                Expression.Multiply(
                    Expression.Call(
                        typeof(Math),
                        nameof(Math.Round),
                        null,
                        Expression.Divide(originalExpression.ToReturnType(typeof(double)), _rounding),
                        Expression.Constant(0, typeof(int))),
                    _rounding);

            return
                Expression.Call(
                typeof(string),
                nameof(string.Format),
                null,
                Expression.Constant("{0} : {1}"),
                numericExpression.ToReturnType(typeof(object)),
                Expression.Add(
                    numericExpression,
                    Expression.Constant(Math.Pow(10, Rounding))).ToReturnType(typeof(object)));
        }
        else
        {
            return Expression.Call(
                originalExpression,
                nameof(ToString),
                null);
        }
    }

    private NewExpression GetDateTimeExpressionForPercision(Expression originalExpression)
    {
        return Expression.New(
                                typeof(DateTime).GetConstructor(BindingFlags.Public | BindingFlags.Instance, new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }),
                                Expression.Property(originalExpression, nameof(DateTime.Year)),

                                Percision > DateTimePercision.Month
                                ? Expression.Constant(1)
                                : Expression.Property(originalExpression, nameof(DateTime.Month)),

                                Percision > DateTimePercision.Day
                                ? Percision > DateTimePercision.Week
                                ? Expression.Constant(1)
                                : Expression.Property(originalExpression, nameof(DateTime.Day))
                                : Expression.Property(originalExpression, nameof(DateTime.Day)),

                                Percision > DateTimePercision.Hour
                                ? Expression.Constant(1)
                                : Expression.Property(originalExpression, nameof(DateTime.Hour)),

                                Percision > DateTimePercision.Exact
                                ? Expression.Constant(1)
                                : Expression.Property(originalExpression, nameof(DateTime.Minute)),

                                Expression.Constant(1));
    }

    private string DbDatetimeSegment => Percision switch
    {
        DateTimePercision.Exact => "%Y%m%d %H%M",
        DateTimePercision.Hour => "%Y%m%d %H",
        DateTimePercision.Day => "%Y%m%d",
        DateTimePercision.Week => "%Y%m%W",
        DateTimePercision.Month => "%Y%m",
        DateTimePercision.Year => "%Y",
        _ => "%Y%m%d %H%M"
    };

    private string GetDisplayPercisionStringFormat => Percision switch
    {
        DateTimePercision.Exact => "yy - MMM - ddd \n hh:mm t",
        DateTimePercision.Hour => "ddd - MMM - y \n HH",
        DateTimePercision.Week => "dd - MM - yy",
        DateTimePercision.Day => "ddd - MMM - yy",
        DateTimePercision.Month => "MMM yy",
        DateTimePercision.Year => "yyyy",
        _ => "yy - MMM - ddd \n hh:mm t"
    };
}