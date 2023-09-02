namespace DailyTracker.Application;

public sealed partial class DomainEntityFilter<TEntity> : DomainEntityFilterBase where TEntity : class,IBaseEntity
{
    private readonly IMediator _mediator;
    public DomainEntityFilter(IMediator mediator)
        : base(typeof(TEntity)) => _mediator = mediator;

    protected override void AddCurrentFilter()
    {
        var _tempFilter = GetCurrentFilterAsFilterCriteriaItem(); 

        if (FilterCriteriaItems.Where(_ => _.Equals(_tempFilter)).Any())
        {
            return;
        }

        FilterCriteriaItems.Add(_tempFilter);

        OnPropertyChanged(nameof(CanSpecifyConcatationMethod));
        
        FlushCurrentFilterCommand.NotifyCanExecuteChanged();
        DeleteFilterItemCommand.NotifyCanExecuteChanged();
    }

    protected override bool CanSubmitCriteria()
    {
        if (IsBoolean)
        {
            return true;
        }

        if (ToFilterProperty is null || SelectedMethod is null || (ToFilterProperty.PropertyType.IsValueType && ParameterObject is null))
        {
            return false;
        }

        try
        {
            var _result = ParameterObject.TryGetAsType(ToFilterProperty.PropertyType, out var _convertedObject);
            if (_result)
            {
                ParameterObject = _convertedObject;
            }

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }

    public override Expression<Func<TEntity, bool>> GetCurrentFilter()
    {
        var _firstFilter = BaseFilterCriteriaItem;
        var _paramExpression = Expression.Parameter(_entityType, "_entity");

        if (_firstFilter is null)
        {
            return null;
        }

        var _tempFilter = _firstFilter.GetFilterCriteriaItemFinalExpression(_paramExpression);

        foreach (var _filter in FilterCriteriaItems)
        {
            if (_filter == _firstFilter)
            {
                continue;
            }
            var _currnetFilter = _filter.GetFilterCriteriaItemFinalExpression(_paramExpression);

            _tempFilter = _filter.ConcatationMethod switch
            {
                FilterItemsConcatationMethod.Or => Expression.OrElse(_tempFilter, _currnetFilter),
                FilterItemsConcatationMethod.And => Expression.AndAlso(_tempFilter, _currnetFilter),
                _ => throw new NotImplementedException("[DomainEntityFilterBase] GetCurrentFilter")
            };
        }

        return Expression.Lambda<Func<TEntity, bool>>(_tempFilter, _paramExpression);
    }

    public override Func<string, string, Task<IEnumerable<object>>> SuggestionsGetter
    {
        get => (PropertyName, PropertyValue) =>
                        {
                            if (ToFilterProperty is null)
                            {
                                return Task.FromResult<IEnumerable<object>>(null);
                            }

                            if ((SelectedPropertyExtension is null || SelectedPropertyExtension.ReturnType is null) && ToFilterProperty.PropertyType == typeof(string))
                            {
                                return _mediator.Send(new GetEntityDistnitctPropertyValuesQuery<TEntity>(PropertyName, PropertyValue));
                            }

                            if (SelectedPropertyExtension.GetInnermostDeclaringType().IsAssignableTo(typeof(IBaseEntity)) && SelectedPropertyExtension.GetInnermostSelectedMember() is PropertyInfo _prop)
                            {
                                var _request = Activator.CreateInstance(
                                    typeof(GetEntityDistnitctPropertyValuesQuery<>).MakeGenericType(ToFilterProperty.PropertyType),
                                    args: new[] { _prop.Name, ParameterObject?.ToString() ?? "" }) as IRequest<IEnumerable<object>>;

                                return _mediator.Send(_request);
                            }

                            return Task.FromResult<IEnumerable<object>>(null);
                        };

        init => throw new NotImplementedException("Don't set SuggestionsGetter for domainentityfilter, implemented internally");
    }

    protected override DomainEntityFilterBase GetFilterForType(Type type)
    {
        return Activator.CreateInstance(
                typeof(DomainEntityFilter<>).MakeGenericType(type),
                _mediator) as DomainEntityFilterBase;
    }
}
