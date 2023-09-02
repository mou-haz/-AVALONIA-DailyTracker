using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

public sealed record FilterCriteriaItem([DisallowNull] PropertyInfo PropertyInfo, FilterCriteriaItemExtension PropertyExtension, MethodWithDisplayName MethodInfo, object ParameterObject, FilterItemsConcatationMethod? ConcatationMethod, bool Invert)
{
    public string PropertyWithExtensionAsString
    {
        get
        {
            System.Text.StringBuilder _builder = new();
            _builder.Append(PropertyInfo.GetPropertyDisplayName());

            if (PropertyExtension is not null)
            {
                _builder.Append(" . ");
                _builder.Append(PropertyExtension.FilterItemExtensionAsString);
            }

            if (MethodInfo is not null)
            {
                _builder.Append(" ");
                _builder.Append(MethodInfo.DisplayName);
            }

            if (ParameterObject is not null)
            {
                _builder.Append(" ");
                _builder.Append(ParameterObject);
            }

            return _builder.ToString();
        }
    }

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    public bool Equals(FilterCriteriaItem? obj)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    {
        return obj is not null
            && PropertyInfo == obj.PropertyInfo
            && MethodInfo == obj.MethodInfo
            && ParameterObject == obj.ParameterObject
            && Invert == obj.Invert
            && PropertyExtension == obj.PropertyExtension;
    }

    public override int GetHashCode() => HashCode.Combine(
        PropertyInfo.Name,
        MethodInfo.DisplayName,
        ParameterObject,
        PropertyExtension,
        Invert).GetHashCode();

    private Expression GetFilterCriteriaItemPropertyWithExtensionExpression(Expression TopExpression = null)
    {
        TopExpression ??= Expression.Parameter(PropertyInfo.DeclaringType);
        var _propExpression = Expression.Property(TopExpression, PropertyInfo);

        var _fullExpression = PropertyExtension is null
            ? _propExpression
            : PropertyExtension.GetFilterCriteriaItemExtensionExpression(_propExpression);

        return _fullExpression;
    }

    public Expression GetFilterCriteriaItemFinalExpression(Expression TopExpression = null)
    {
        var _method = MethodInfo?.Member as MethodInfo;

        var _propertyExpression = GetFilterCriteriaItemPropertyWithExtensionExpression(TopExpression);

        var _finalExpression = DomainFilterExtensionMethods.GetFinalCallExpressionForMethod(_method, _propertyExpression, ParameterObject);

        if (Invert)
        {
            _finalExpression = Expression.MakeUnary(ExpressionType.Not, _finalExpression, null);
        }

        return _finalExpression;
    }

    public bool IsValid => true;
}