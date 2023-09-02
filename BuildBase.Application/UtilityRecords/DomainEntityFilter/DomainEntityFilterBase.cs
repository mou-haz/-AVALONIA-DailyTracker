using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Ardalis.SmartEnum;

namespace DailyTracker.Base.Application;

public abstract partial class DomainEntityFilterBase : ObservableObject
{
    public virtual ObservableCollection<FilterCriteriaItem> FilterCriteriaItems { get; } = new();

    protected readonly Type _entityType;
    public DomainEntityFilterBase(Type entityType)
    {
        _entityType = entityType;
    }

    public IReadOnlyList<PropertyInfo> ModelProperties =>
        _entityType
        .GetProperties()
        .Where(_ => _.GetAttribute<DisplayAttribute>(false) is not null)
        .ToList();

    [ObservableProperty]
    private FilterItemsConcatationMethod selectedConcatationMethod;

    [ObservableProperty]
    private PropertyInfo toFilterProperty;

    async partial void OnToFilterPropertyChanged(PropertyInfo value)
    {
        UpdateTypeNeededForPropertyAndDependantProps();

        if (value is null)
        {
            return;
        }

        UpdatePropertyExtension();
        UpdatePropertyFilter();

        await UpdateSuggestedObjects();
    }

    private void UpdatePropertyExtension()
    {
        SelectedPropertyExtension = ToFilterProperty?.PropertyType.GetPossibleExtensionsForType() is null
            ? null
            : new PropertyExtension(ToFilterProperty.PropertyType, _ => GetFilterForType(_));
    }

    private void UpdatePropertyFilter()
    {
        PropertyFilter = ToFilterProperty.PropertyType switch
        {
            var _ when IsString => new StringPropertyFilter(),
            var _ when IsDatetime => new DatetimePropertyFilter(),
            var _ when IsClosedEnumeration => new EnumPropertyFilter(),
            var _ when IsEnumerable => new EnumerablePropertyFilter(),
            var _ when IsNumeric => new DoublePropertyFilter(),
            var _ when IsDomainEntity => new DomainEntityPropertyFilter(),
            var _ when IsBoolean => null,
            _ => throw new NotImplementedException()
        };
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PropertyFunctions))]
    private IPropertyFilter propertyFilter;

    partial void OnPropertyFilterChanged(IPropertyFilter value)
    {
        SelectedMethod = null;
        ParameterObject = null;
    }

    public Type TypeNeededForParameter => SelectedPropertyExtension is not null && SelectedPropertyExtension.SelectedExtension is not null
                ? SelectedPropertyExtension.ReturnType
                : (ToFilterProperty?.PropertyType);

    public bool IsBoolean => TypeNeededForParameter?.IsTypeOrNullableType<bool>() ?? false;

    public bool IsNumeric => TypeNeededForParameter?.IsNumericType() ?? false;

    public bool IsString => TypeNeededForParameter?.IsTypeOrNullableType<string>() ?? false;

    public bool IsDatetime => TypeNeededForParameter?.IsTypeOrNullableType<DateTime>() ?? false;

    public bool IsEnumerable => !IsString && (TypeNeededForParameter?.IsDerivedFromType<IEnumerable>() ?? false);

    public bool IsDomainEntity => TypeNeededForParameter?.IsDerivedFromType<IBaseEntity>() ?? false;

    public bool IsClosedEnumeration
    {
        get
        {
            var _typeNeeded = TypeNeededForParameter;
            if (_typeNeeded is null)
            {
                return false;
            }

            var _underlyingType = Nullable.GetUnderlyingType(_typeNeeded);
            return (_underlyingType is not null &&
                (_underlyingType.IsEnum || _underlyingType.IsSmartEnum())) ||
                _typeNeeded.IsEnum || _typeNeeded.IsSmartEnum();
        }
    }

    public bool NeedsParameter => SelectedMethod?.Member is MethodInfo _method && ((_method.IsStatic && _method.GetParameters().Length > 1) || (!_method.IsStatic && _method.GetParameters().Any()));

    [ObservableProperty]
    private bool invert = false;

    public virtual Func<string, string, Task<IEnumerable<object>>> SuggestionsGetter { get; init; }

    public bool CanSpecifyConcatationMethod => FilterCriteriaItems.Count > 0;

    public IEnumerable SuggestedObjects { get; set; }

    private async Task UpdateSuggestedObjects()
    {
        SuggestedObjects = ToFilterProperty switch
        {
            var e when e is null => null,
            
            var e when e.PropertyType.IsEnum => Enum.GetValues(ToFilterProperty.PropertyType),
            
            var e when e.PropertyType.IsSmartEnum() => ToFilterProperty.PropertyType.TryGetValues(out var result)
                ? result
                : throw new Exception("[DomainEntityFilterBase] Could't get enum values"),

            var e when IsString => await SuggestionsGetter(ToFilterProperty.Name, ParameterObject?.ToString() ?? ""),
            _ => null
        };

        OnPropertyChanged(nameof(SuggestedObjects));
    }

    public List<MethodWithDisplayName> PropertyFunctions => PropertyFilter?.PropertyFilterFunctions;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NeedsParameter))]
    private MethodWithDisplayName selectedMethod;

    [ObservableProperty]
    private PropertyExtension selectedPropertyExtension;

    partial void OnSelectedPropertyExtensionChanging(PropertyExtension value)
    {
        if (SelectedPropertyExtension is not null)
        {
            SelectedPropertyExtension.PropertyChanged -= SubExtensionPropertyChanged;
        }
    }

    partial void OnSelectedPropertyExtensionChanged(PropertyExtension value)
    {
        if (SelectedPropertyExtension is not null)
        {
            SelectedPropertyExtension.PropertyChanged += SubExtensionPropertyChanged;
        }
        UpdateTypeNeededForPropertyAndDependantProps();
    }

    private void SubExtensionPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PropertyExtension.ReturnType))
        {
            UpdateTypeNeededForPropertyAndDependantProps();

            UpdatePropertyFilter();
        }
    }

    private void UpdateTypeNeededForPropertyAndDependantProps()
    {
        OnPropertyChanged(nameof(TypeNeededForParameter));
        OnPropertyChanged(nameof(IsString));
        OnPropertyChanged(nameof(IsDatetime));
        OnPropertyChanged(nameof(IsClosedEnumeration));
        OnPropertyChanged(nameof(IsNumeric));
            
        AddCurrentFilterCommand.NotifyCanExecuteChanged();
    }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AddCurrentFilterCommand))]
    [NotifyPropertyChangedFor(nameof(SuggestedObjects))]
    private object parameterObject;

    async partial void OnParameterObjectChanged(object value)
    {
        if (IsString)
        {
            await UpdateSuggestedObjects();
        }
    }

    [RelayCommand(CanExecute = nameof(CanDeleteFilterItem))]
    protected void DeleteFilterItem(FilterCriteriaItem filterCriteriaItem)
    {
        _ = FilterCriteriaItems.Remove(filterCriteriaItem);

        OnPropertyChanged(nameof(CanSpecifyConcatationMethod));
        
        FlushCurrentFilterCommand.NotifyCanExecuteChanged();
        DeleteFilterItemCommand.NotifyCanExecuteChanged();
    }

    private bool CanDeleteFilterItem(FilterCriteriaItem filterCriteriaItem)
    {
        return filterCriteriaItem != BaseFilterCriteriaItem || FilterCriteriaItems.Count == 1;
    }

    protected FilterCriteriaItem BaseFilterCriteriaItem => FilterCriteriaItems.Where(_ => _.ConcatationMethod is null).FirstOrDefault();

    [RelayCommand(CanExecute = nameof(CanSubmitCriteria))]
    protected abstract void AddCurrentFilter();

    protected abstract bool CanSubmitCriteria();

    public abstract Expression GetCurrentFilter();
    
    [RelayCommand(CanExecute =nameof(CanFlushCurrentFilter))]
    public void FlushCurrentFilter()
    {
        FilterCriteriaItems.Clear();
        OnPropertyChanged(nameof(CanSpecifyConcatationMethod));
    }

    private bool CanFlushCurrentFilter()
    {
        return FilterCriteriaItems?.Count > 0;
    }

    public FilterCriteriaItem GetCurrentFilterAsFilterCriteriaItem()
    {
        FilterItemsConcatationMethod? _concatMethod = CanSpecifyConcatationMethod
           ? SelectedConcatationMethod
           : null;

        var _genericArgType = ToFilterProperty.PropertyType.GenericTypeArguments.FirstOrDefault();
        _genericArgType ??= _entityType;

        var _selectedMethod = (SelectedMethod is null || SelectedMethod.Member is not MethodInfo _method)
            ? null : _method.ContainsGenericParameters
            ? SelectedMethod with { Member = _method.MakeGenericMethod(_genericArgType) }
            : SelectedMethod;

        var _propertyExtension = SelectedPropertyExtension?.GetAsFilterCriteriaItemExtension();
        
        return new(ToFilterProperty,
                   _propertyExtension,
                   _selectedMethod,
                   ParameterObject,
                   _concatMethod,
                   Invert);
    }

    protected abstract DomainEntityFilterBase GetFilterForType(Type type);
}