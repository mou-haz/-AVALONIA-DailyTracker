using System.Collections;
using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

public sealed partial class PropertyExtension : ObservableObject
{
    private readonly Type _propType;
    private readonly Func<Type, DomainEntityFilterBase> SpecificFilterGetter;
    public IEnumerable<MethodWithDisplayName> PossibleExtensions { get; }

    public PropertyExtension(Type propType, Func<Type, DomainEntityFilterBase> specificFilterGetter)
    {
        _propType = propType;
        PossibleExtensions = propType.GetPossibleExtensionsForType();
        SpecificFilterGetter = specificFilterGetter;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeedsSpecificFilter))]
    [NotifyPropertyChangedFor(nameof(ReturnType))]
    private MethodWithDisplayName selectedExtension;

    partial void OnSelectedExtensionChanged(MethodWithDisplayName value)
    {
        UpdateSubExtension();

        UpdateSpecificFilter();
    }

    public bool CanTakeSubExtension => SelectedExtension is not null &&
        (SelectedExtension.Member.GetUnderlyingType().IsDerivedFromType<IBaseEntity>() ||
        (SelectedExtension.Member.GetUnderlyingType().IsDerivedFromType<IEnumerable>() && SelectedExtension.Member.GetUnderlyingType() != typeof(string)));

    private void UpdateSubExtension()
    {
        if (SubExtension is not null)
        {
            SubExtension.PropertyChanged -= SubExtensionPropertyChanged;
        }

        SubExtension = CanTakeSubExtension 
            ? new PropertyExtension(SelectedExtension.Member.GetUnderlyingType(), SpecificFilterGetter) 
            : null;

        if (SubExtension is not null)
        {
            SubExtension.PropertyChanged += SubExtensionPropertyChanged;
        }
    }

    private void SubExtensionPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ReturnType))
        {
            OnPropertyChanged(nameof(ReturnType));
        }
    }

    [ObservableProperty]
    private PropertyExtension _subExtension = null;

    public bool NeedsSpecificFilter => SelectedExtension is not null &&
        SelectedExtension.Member is MethodInfo _method &&
        _method.GetParameters().Any(_ => _.ParameterType.IsFuncThatTakesTwoGenericArgs());

    private void UpdateSpecificFilter()
    {
        SpecificFilter = NeedsSpecificFilter
            ? SpecificFilterGetter(_propType.GetGenericArguments().First())
            : null;
    }

    [ObservableProperty]
    private DomainEntityFilterBase _specificFilter = null;

    public Expression ExtensionFullExpression(Expression TopExpression)
    {
        SpecificFilter?.AddCurrentFilterCommand.TryExecute();
        var ArgumentExpression = SpecificFilter?.GetCurrentFilter();

        return (SubExtension is null || SubExtension.SelectedExtension is null)
            ? AddCurrentToExpression(TopExpression)
            : SubExtension.ExtensionFullExpression(AddCurrentToExpression(TopExpression));

        Expression AddCurrentToExpression(Expression _topExpression)
        {
            return SelectedExtension.Member switch
            {
                var e when e is PropertyInfo _prop => Expression.Property(_topExpression, _prop),
                var e when e is MethodInfo _method => GetCallExpressionForMethodAndArguments(_topExpression, _method),
                var e when e is null => _topExpression,
                _ => throw new NotImplementedException("[PropertyExtension].ExtensionFullExpression AddCurrentToTopExpression ")
            };
        }

        MethodCallExpression GetCallExpressionForMethodAndArguments(Expression _topExpression, MethodInfo _method)
        {
            if (_method.IsGenericMethod)
            {
                var _genericType = _propType.GetGenericArguments().Any()
                    ? _propType.GetGenericArguments().First()
                    : _propType;

                _method = _method.MakeGenericMethod(_genericType);
            }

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

    public Type ReturnType => (SubExtension is null || SubExtension.SelectedExtension is null)
        ? SelectedExtension?.Member.GetUnderlyingType() ?? null
        : SubExtension.ReturnType;

    public Type GetInnermostDeclaringType() => (SubExtension is null || SubExtension.SelectedExtension is null)
        ? _propType ?? null
        : SubExtension.GetInnermostDeclaringType();

    public MemberInfo GetInnermostSelectedMember() => (SubExtension is null || SubExtension.SelectedExtension is null)
        ? SelectedExtension?.Member ?? null
        : SubExtension.GetInnermostSelectedMember();

    public FilterCriteriaItemExtension GetAsFilterCriteriaItemExtension()
    {
        if (SelectedExtension is null)
        {
            return null;
        }

        var _modifiedSelectedItem = (SelectedExtension.Member is MethodInfo _method && _method.IsGenericMethod)
           ? SelectedExtension with
           {
               Member = _method.MakeGenericMethod(
                   _propType.GetGenericArguments().Any()
                   ? _propType.GetGenericArguments().First() : _propType)
           }
           : SelectedExtension;

        return new FilterCriteriaItemExtension(
            _modifiedSelectedItem,
            SubExtension?.GetAsFilterCriteriaItemExtension(),
            SpecificFilter?.GetCurrentFilterAsFilterCriteriaItem());
    }
}