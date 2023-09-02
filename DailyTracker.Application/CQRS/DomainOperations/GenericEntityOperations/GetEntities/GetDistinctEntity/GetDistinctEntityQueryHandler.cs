using System.ComponentModel.DataAnnotations.Schema;

namespace DailyTracker.Application.DomainOperations;
internal class GetDistinctEntityQueryHandler<TEntity> : IQueryHandler<GetDistinctEntityQuery<TEntity>, TEntity> where TEntity : class, IBaseEntity
{
    protected readonly IEntityRepository<TEntity> _entitiesRepository;

    public GetDistinctEntityQueryHandler(IEntityRepository<TEntity> entitiesRepository)
    {
        _entitiesRepository = entitiesRepository;
    }

    public async virtual Task<TEntity> Handle(GetDistinctEntityQuery<TEntity> query, CancellationToken cancellationToken)
    {
        var paramExpression = Expression.Parameter(typeof(TEntity));
        var newExpression = Expression.New(typeof(TEntity).GetConstructor(Type.EmptyTypes));

        List<MemberAssignment> blockAssignExpressions = new();

        foreach (var property in GetDistinctableEntityProperties(typeof(TEntity)))
        {
            var propExpression = GetExpressionForProperty(property, paramExpression, query.Default);

            if (propExpression != null)
            {
                blockAssignExpressions.Add(Expression.Bind(property, propExpression));
            }
        }

        var distinctEntity = await _entitiesRepository.GetAsEnumerableAsync(
            new SelectorRequestConfig<TEntity, TEntity>(
                Select:
                Expression.Lambda<Func<TEntity, TEntity>>(
                    Expression.MemberInit(newExpression,
                    blockAssignExpressions),
                    paramExpression),
                Where:
                Expression.Lambda<Func<TEntity, bool>>(
                    Expression.Equal(
                        Expression.Convert(Expression.Property(paramExpression, query.PropertyName), typeof(object)),
                        Expression.Constant(query.Value, typeof(object))),
                    paramExpression),
                Take: 1))
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

        return distinctEntity;
    }

    private IEnumerable<PropertyInfo> GetDistinctableEntityProperties(Type type)
    {
        return type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.SetProperty)
            .Where(_ => _.SetMethod != null &&
            _.GetCustomAttribute<NotMappedAttribute>() is null &&
            _.PropertyType.CanGetDistinctForType());
    }

    private Expression GetExpressionForProperty(PropertyInfo property, ParameterExpression paramExpression, TEntity defaultModel = default)
    {
        if (property.PropertyType == typeof(DateTime))
        {
            return GetDatetimeExpressionForProperty(property, paramExpression);
        }
        else if (property.PropertyType == typeof(DateTime?) )
        {
            return GetNullableDatetimeExpressionForProperty(property, paramExpression);
        }

        var propertyExpression = Expression.Property(paramExpression, property);
        var GetSingleDistinctMethod = DbFunctionsExtensions.GetSingleDistincMethodForType(property.PropertyType);

        if (GetSingleDistinctMethod == null)
        {
            return null;
        }

        return Expression.Call(
            null,
            GetSingleDistinctMethod,
            propertyExpression,
            Expression.Constant(property.GetValue(defaultModel)).ToReturnType(property.PropertyType));
    }

    Expression GetDatetimeExpressionForProperty(PropertyInfo property, ParameterExpression parameterExpression)
    {
        var propertyExpression = Expression.Property(parameterExpression, property);

        var GetSingleDistinctMethod = DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(int));

        Expression newDateExpression =
            Expression.New(
                typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }),
                GetDatetimePartsDistinct(nameof(DateTime.Year)),
                GetDatetimePartsDistinct(nameof(DateTime.Month)),
                GetDatetimePartsDistinct(nameof(DateTime.Day)),
                GetDatetimePartsDistinct(nameof(DateTime.Hour)),
                GetDatetimePartsDistinct(nameof(DateTime.Minute)),
                Expression.Constant(0));

        if (property.PropertyType == typeof(DateTime?))
        {
            newDateExpression = newDateExpression.ToReturnType(typeof(DateTime?));
        }

        return newDateExpression;

        Expression GetDatetimePartsDistinct(string PartName)
        {
            var _datetimeProp = typeof(DateTime).GetProperty(PartName);

            MemberExpression _datetimePropExpression;
            if (property.PropertyType == typeof(DateTime?))
            {
                _datetimePropExpression =
                    Expression.Property(
                        Expression.Property(propertyExpression, nameof(Nullable<DateTime>.Value)),
                        _datetimeProp);
            }
            else
            {
                _datetimePropExpression = Expression.Property(propertyExpression, _datetimeProp);
            }

            return Expression.Call(
                null,
                GetSingleDistinctMethod,
                _datetimePropExpression,
                Expression.Constant(_datetimeProp.GetValue(DateTime.Now)));
        }
    }

    Expression GetNullableDatetimeExpressionForProperty(PropertyInfo property, ParameterExpression parameterExpression)
    {
        var propertyExpression = Expression.Property(parameterExpression, property);

        var GetSingleDistinctMethod = DbFunctionsExtensions.GetSingleDistincMethodForType(typeof(int?));

        Expression newDateExpression =
            Expression.Call(
                typeof(DbFunctionsExtensions).GetMethod(nameof(DbFunctionsExtensions.NullableDatetimeGetter)),
                GetDatetimePartsDistinct(nameof(DateTime.Year)),
                GetDatetimePartsDistinct(nameof(DateTime.Month)),
                GetDatetimePartsDistinct(nameof(DateTime.Day)),
                GetDatetimePartsDistinct(nameof(DateTime.Hour)),
                GetDatetimePartsDistinct(nameof(DateTime.Minute)),
                Expression.Constant(null,typeof(int?)));

        return newDateExpression;

        Expression GetDatetimePartsDistinct(string PartName)
        {
            var _datetimePropExpression =
                Expression.Property(
                    Expression.Property(propertyExpression, nameof(Nullable<DateTime>.Value)),
                    typeof(DateTime).GetProperty(PartName))
                .ToReturnType<int?>();

            return Expression.Call(
                null,
                GetSingleDistinctMethod,
                _datetimePropExpression,
                Expression.Constant(null,typeof(int?)));
        }
    }
}