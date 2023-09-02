using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

public sealed record PieChartRequestConfig(
    Expression QueryFilter,
    PropertyInfo GroupProperty,
    PropertyInfo SortProperty,
    AggregateTypes AggregateType,
    Func<Expression, Type, Expression> GetAdjustedForDisplayMemberExpress,
    Func<MemberExpression, Expression> GetAdjustedForGroupingMemberExpress);
