using System.Collections;
//using DevExpress.Data.Filtering;
//using DevExpress.WinUI.Grid;

namespace DailyTracker.Application.ViewModels;

//public static class FilteringOrderingHelpers
//{
//    public static Expression<Func<TEntity, bool>> GetAsFilterExpressions<TEntity>(this CriteriaOperator Filter) where TEntity : IBaseEntity
//        => Filter.Match(

//            binary: GetBinaryExpression<TEntity>,

//            function: GetFunctionExpression<TEntity>,

//            and: filters => filters.Aggregate((firstFilter, secFilter) => firstFilter.AndAlso(secFilter)),

//            or: filters => filters.Aggregate((firstFilter, secFilter) => firstFilter.Or(secFilter)),

//            not: filter => Expression.Lambda<Func<TEntity, bool>>(Expression.Not(filter.Body), filter.Parameters[0]),

//            @null: null
//        );

//    private static Expression<Func<TEntity, bool>> GetBinaryExpression<TEntity>(string propertyName, object _value, BinaryOperatorType type)
//    {
//        var value = _value is IEnumerable _enumerable ? _enumerable.OfType<object>().First() : _value;

//        var paramExp = Expression.Parameter(typeof(TEntity));
//        var propExp = Expression.PropertyOrField(paramExp, propertyName);
//        var valExp = Expression.Constant(value, value.GetType());

//        Func<Expression, Expression, BinaryExpression> binaryExpression = type switch
//        {
//            BinaryOperatorType.Equal => Expression.Equal,
//            BinaryOperatorType.NotEqual => Expression.NotEqual,
//            BinaryOperatorType.Greater => Expression.GreaterThan,
//            BinaryOperatorType.GreaterOrEqual => Expression.GreaterThanOrEqual,
//            BinaryOperatorType.Less => Expression.LessThan,
//            BinaryOperatorType.LessOrEqual => Expression.LessThanOrEqual,
//            _ => throw new InvalidOperationException(string.Format("Can't convert '{0}' FilterCriteria to IssueFilter (type = '{1}', value = '{2}')", propertyName, type, value)),
//        };

//        return Expression.Lambda<Func<TEntity, bool>>(binaryExpression(propExp, valExp), paramExp);
//    }

//    private static Expression<Func<TModel, bool>> GetFunctionExpression<TModel>(string propertyName, object _value, FunctionOperatorType type)
//    {
//        var value = _value is IEnumerable _enumerable ? _enumerable.OfType<object>().First() : _value;

//        var paramExp = Expression.Parameter(typeof(TModel));
//        var propExp = Expression.PropertyOrField(paramExp, propertyName);
//        var valExp = Expression.Constant(value, value.GetType());

//        Expression functionExpression = type switch
//        {
//            FunctionOperatorType.Contains =>
//            Expression.Call(
//                propExp,
//                Extensions.GetStringMethod(nameof(string.Contains)),
//                valExp),

//            FunctionOperatorType.StartsWith =>
//            Expression.Call(
//                propExp,
//                Extensions.GetStringMethod(nameof(string.StartsWith)),
//                valExp),

//            FunctionOperatorType.EndsWith =>
//            Expression.Call(
//                propExp,
//                Extensions.GetStringMethod(nameof(string.EndsWith)),
//                valExp),

//            FunctionOperatorType.IsNull => Expression.Equal(propExp, Expression.Constant(null)),

//            FunctionOperatorType.IsNullOrEmpty =>
//            Expression.Call(
//                typeof(string),
//                nameof(string.IsNullOrEmpty),
//                null,
//                valExp),
//            _ => throw new InvalidOperationException(string.Format("Can't convert '{0}' FilterCriteria to IssueFilter (type = '{1}', value = '{2}')", propertyName, type, value)),
//        };

//        return Expression.Lambda<Func<TModel, bool>>(functionExpression, paramExp);
//    }
//    public record OrderExpressions<TModel>(List<Expression<Func<TModel, object>>> OrderBy, List<Expression<Func<TModel, object>>> OrderByDescending);

//    public static OrderExpressions<TEntity> GetAsOrderExpressions<TEntity>(this SortDefinition[] SortDefinitions) where TEntity : IBaseEntity
//    {
//        if (SortDefinitions.Length == 0)
//            return null;

//        var groups = SortDefinitions.GroupBy(_ => _.Direction).ToDictionary(_ => _.Key, _ => _.AsEnumerable());
//        var paramExp = Expression.Parameter(typeof(TEntity));

//        var OrderBy =
//            groups.TryGetValue(ListSortDirection.Ascending, out var enumerableSortDefinitions)
//            ? enumerableSortDefinitions
//            .Select(prop =>
//                Expression.Lambda<Func<TEntity, object>>(
//                    Expression.PropertyOrField(paramExp, prop.PropertyName).ToReturnType<object>(),
//                    paramExp))
//            .ToList()
//            : null;

//        var OrderByDesc =
//            groups.TryGetValue(ListSortDirection.Descending, out enumerableSortDefinitions)
//            ? enumerableSortDefinitions
//            .Select(prop =>
//                Expression.Lambda<Func<TEntity, object>>(
//                    Expression.PropertyOrField(paramExp, prop.PropertyName).ToReturnType<object>(),
//                    paramExp))
//            .ToList()
//            : null;

//        return new OrderExpressions<TEntity>(OrderBy, OrderByDesc);
//    }
//}
