using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

public sealed record FilterCriteriaItemExtension([DisallowNull] MethodWithDisplayName SelectedExtension, FilterCriteriaItemExtension SubExtension, FilterCriteriaItem SubFilter)
{
    public string FilterItemExtensionAsString => SelectedExtension is null
        ? ""
        : $"{SelectedExtension.DisplayName} {(SubFilter is null ? "" : $"( {SubFilter.PropertyWithExtensionAsString} )")} {(SubExtension is null ? "" : $" . {SubExtension.FilterItemExtensionAsString}")}";

    public Expression GetFilterCriteriaItemExtensionExpression(Expression TopExpression)
    {
        var _subFilterExpression = GetSubFilterExpressionForArgument();

        var _currentAddedToTopExpression = DomainFilterExtensionMethods.AddCurrentToExpression(
            SelectedExtension.Member,
            TopExpression,
            _subFilterExpression);

        return (SubExtension is null || SubExtension.SelectedExtension is null)
            ? _currentAddedToTopExpression
            : SubExtension.GetFilterCriteriaItemExtensionExpression(_currentAddedToTopExpression);

        Expression GetSubFilterExpressionForArgument()
        {
            if (SubFilter is null)
            {
                return null;
            }

            var _genericTypeForFilterArg = SelectedExtension.Member is MethodInfo _method
                ? _method.GetGenericArguments().First()
                : throw new ArgumentException("[FilterCriteriaItemExtension] [GetSubFilterExpressionForArgument] Couldn't find generic arg");

            var _parameterExpression = Expression.Parameter(_genericTypeForFilterArg);
            var _tempResult = SubFilter.GetFilterCriteriaItemFinalExpression(_parameterExpression);

            return Expression.Lambda(_tempResult, _parameterExpression);
        }
    }

#pragma warning disable CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    public bool Equals(FilterCriteriaItemExtension? obj)
#pragma warning restore CS8632 // The annotation for nullable reference types should only be used in code within a '#nullable' annotations context.
    {
        return obj is null
            ? false
            : SelectedExtension == obj.SelectedExtension
               && SubExtension == obj.SubExtension
               && SubFilter == obj.SubFilter;
    }

    public override int GetHashCode()
    {
        return HashCode
            .Combine(SelectedExtension.DisplayName,
                                SubFilter?.GetHashCode(),
                                SubExtension?.GetHashCode())
            .GetHashCode();
    }

    public bool IsValid => (SubExtension?.IsValid ?? true) &&
                (NeedSubFilter
                ? (SubFilter?.IsValid ?? false)
                : (SubFilter is null));

    private bool NeedSubFilter => SelectedExtension.Member is MethodInfo _method &&
        _method.GetParameters().Any(_ => _.ParameterType.IsFuncThatTakesTwoGenericArgs());
}
