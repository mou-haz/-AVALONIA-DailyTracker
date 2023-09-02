using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

public sealed record SeriesChartRequestConfig(
    Expression QueryFilter,
    PropertyInfo GroupProperty,
    PropertyInfo SortProperty,
    PropertyInfo XAxisProperty,
    AggregateTypes aggregateType,
    ChartType chartType,
    Func<Expression, Type, Expression> GetAdjustedForDisplayMemberExpress,
    Func<MemberExpression, Expression> GetAdjustedForGroupingMemberExpress);
