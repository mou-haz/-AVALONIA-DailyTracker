using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

internal static class DomainFilterExtensionMethods
{
    internal static IEnumerable<MethodWithDisplayName> GetPossibleExtensionsForType(this Type _type)
    {
        return _type switch
        {
            var e when e is null => null,

            var e when e.IsDerivedFromType<IBaseEntity>() => _type.GetProperties()
            .Where(_ => _.GetAttribute<DisplayAttribute>(false) is not null)
            .Select(_ => new MethodWithDisplayName(_.GetPropertyDisplayName(), _))
            .ToList(),

            var e when e.IsDerivedFromType<IEnumerable>() && e != typeof(string) =>
            new List<MethodWithDisplayName>()
            {
                new MethodWithDisplayName(
                    "العدد",
                    typeof(Enumerable).GetMethods()
                    .Where(_ => _.Name == nameof(Enumerable.Count) && _.GetParameters().Length == 1)
                    .Single()),
                new MethodWithDisplayName(
                    "العدد بعد الفلترة",
                    typeof(Enumerable).GetMethods()
                    .Where(_ => _.Name == nameof(Enumerable.Count) && _.GetParameters().Length == 2)
                    .Single()),
                new MethodWithDisplayName(
                    "أي العناصر يطابق الشرط",
                    typeof(Enumerable).GetMethods()
                    .Where(_ => _.Name == nameof(Enumerable.Any) && _.GetParameters().Length == 2)
                    .Single()),
                new MethodWithDisplayName(
                    "كل العناصر تطابق الشرط",
                    typeof(Enumerable).GetMethods()
                    .Where(_ => _.Name == nameof(Enumerable.All) && _.GetParameters().Length == 2)
                    .Single())
            },

            _ => null
        };
    }
    internal static Expression GetFinalCallExpressionForMethod(MethodInfo _method, Expression _propertyExpression, object _argument)
    {
        var _argumentExpression = Expression.Constant(
            _argument is null
            ? null
            : Convert.ChangeType(_argument, PropertyFinalReturn()));

        return _method switch
        {
            var _ when PropertyFinalReturnIsBool() => _propertyExpression,

            var _ when _method.IsStatic && _method.ReturnType == typeof(bool) && _method.GetParameters().Length == 2 => Expression.Call(
                null,
                _method,
                _propertyExpression,
                _argumentExpression),

            var e when e is GreaterThanMethod => Expression.GreaterThan(_propertyExpression, _argumentExpression),

            var e when e is LessThanMethod => Expression.LessThan(_propertyExpression, _argumentExpression),

            var e when e is GreaterThanOrEqualsMethod => Expression.GreaterThanOrEqual(_propertyExpression, _argumentExpression),

            var e when e is LessThanOrEqualsMethod => Expression.LessThanOrEqual(_propertyExpression, _argumentExpression),

            var e when e is EqualsMethod => Expression.Equal(_propertyExpression, _argumentExpression),

            var e when e is null => throw new Exception("[DomainFilterExtensionMethods] Method can't be null when member expression is not bool"),

            _ => Expression.Call(_propertyExpression, _method, _argumentExpression)
        };

        Type PropertyFinalReturn() => _propertyExpression switch
        {
            var _ when _propertyExpression is MemberExpression _member => _member.Member.GetUnderlyingType(),
            var _ when _propertyExpression is MethodCallExpression _methodCall => _methodCall.Method.ReturnType,
            _ => null
        };

        bool PropertyFinalReturnIsBool() =>
            PropertyFinalReturn()?.IsTypeOrNullableType<bool>() ?? false;
    }

    internal static Expression AddCurrentToExpression(MemberInfo memberToAdd, Expression _topExpression, Expression ArgumentExpression)
    {
        return memberToAdd switch
        {
            var e when e is PropertyInfo _prop => Expression.Property(_topExpression, _prop),
            var e when e is MethodInfo _method => GetCallExpressionForMethodAndArguments(_topExpression, _method,ArgumentExpression),
            var e when e is null => _topExpression,
            _ => throw new NotImplementedException("[PropertyExtension].ExtensionFullExpression AddCurrentToTopExpression ")
        };
    }

    internal static MethodCallExpression GetCallExpressionForMethodAndArguments(
        Expression _topExpression,
        MethodInfo _method,
        Expression ArgumentExpression)
    {
        var argExpressionArray = _method.GetParameters().Length switch
        {
            0 => null,
            1 => new[] { _method.IsStatic ? _topExpression : ArgumentExpression },
            2 => new[] { _topExpression, ArgumentExpression },
            _ => throw new NotImplementedException("[PropertyExtension].ExtensionFullExpression  parameters needed ")
        };

        return _method.IsStatic
            ? Expression.Call(null, _method, argExpressionArray)
            : Expression.Call(_topExpression, _method, argExpressionArray);
    }
}
