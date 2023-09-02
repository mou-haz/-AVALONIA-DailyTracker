using System.Linq.Expressions;

namespace DailyTracker.Base.Application;

//https://stackoverflow.com/a/66336173
public static partial class ExpressionsExtensions
{
    public static Expression<Func<T, Result>> AndAlso<T, Result>(this Expression<Func<T, Result>> leftExpression,
        Expression<Func<T, Result>> rightExpression)
    {
        if (rightExpression == null)
            return leftExpression;

        return Combine(leftExpression, rightExpression, Expression.AndAlso);
    }
    public static Expression<Func<T, Result>> Or<T, Result>(this Expression<Func<T, Result>> leftExpression,
        Expression<Func<T, Result>> rightExpression)
    {
        if (rightExpression == null)
            return leftExpression;

        return Combine(leftExpression, rightExpression, Expression.Or);
    }

    public static Expression<Func<T, Result>> Combine<T, Result>(Expression<Func<T, Result>> leftExpression, Expression<Func<T, Result>> rightExpression, Func<Expression, Expression, BinaryExpression> combineOperator)
    {
        var leftParameter = leftExpression.Parameters[0];
        var rightParameter = rightExpression.Parameters[0];

        var visitor = new ReplaceParameterVisitor(rightParameter, leftParameter);

        var leftBody = leftExpression.Body;
        var rightBody = visitor.Visit(rightExpression.Body);

        return Expression.Lambda<Func<T, Result>>(combineOperator(leftBody, rightBody), leftParameter);
    }
    
    public static LambdaExpression CreateLambdaExpression(Type inputType, Type returnType, Expression body,ParameterExpression paramExpression = null)
    {
        // Get the generic type arguments for Func<T, bool>
        var funcType = typeof(Func<,>).MakeGenericType(inputType, returnType);

        // Get the Lambda method with the generic type arguments
        var lambdaMethod = typeof(Expression)
            .GetMethods()
            .Where(m => m.Name == nameof(Expression.Lambda) &&
                m.IsGenericMethod &&
                m.GetGenericArguments().Length == 1 &&
                m.GetParameters().Length == 2 &&
                m.GetParameters()[0].ParameterType == typeof(Expression) &&
                m.GetParameters()[1].ParameterType == typeof(ParameterExpression[]))
            .FirstOrDefault() ?? throw new InvalidOperationException("Unable to find the Lambda method with the correct signature.");

        paramExpression ??= Expression.Parameter(inputType, "input");

        // Call the generic Lambda method with the body and parameter array
        var lambda = (LambdaExpression)lambdaMethod.MakeGenericMethod(funcType).Invoke(null, new object[] { body, new[] { paramExpression } });

        return lambda;
    }

    public static Expression<Func<TSource, TDestination>> Combine<TSource, TDestination>(params Expression<Func<TSource, TDestination>>[] selectors)
    {
        var param = Expression.Parameter(typeof(TSource), "x");
        return Expression.Lambda<Func<TSource, TDestination>>(
            Expression.MemberInit(
                Expression.New(typeof(TDestination).GetConstructor(Type.EmptyTypes)),
                from selector in selectors
                let replace = new ReplaceParameterVisitor(
                      selector.Parameters[0], param)
                from binding in ((MemberInitExpression)selector.Body).Bindings
                      .OfType<MemberAssignment>()
                select Expression.Bind(binding.Member,
                      replace.VisitAndConvert(binding.Expression, "Combine")))
            , param);
    }

    private class ReplaceParameterVisitor : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParameter;
        private readonly ParameterExpression _newParameter;

        public ReplaceParameterVisitor(ParameterExpression oldParameter, ParameterExpression newParameter)
        {
            _oldParameter = oldParameter;
            _newParameter = newParameter;
        }

        protected override Expression VisitParameter(ParameterExpression node)
        {
            return ReferenceEquals(node, _oldParameter) ? _newParameter : base.VisitParameter(node);
        }
    }

    public static Expression<Func<T, Return>> ToReturnType<T, Origin, Return>(this Expression<Func<T, Origin>> exp) 
        => exp.ToReturnType(typeof(Return)) as Expression<Func<T, Return>>;

    public static Expression ToReturnType(this Expression toConvert, Type toType) 
        => Expression.Convert(toConvert, toType);

    public static Expression ToReturnType<ToType>(this Expression toConvert)
        => Expression.Convert(toConvert, typeof(ToType));

    public static Expression GetMaxForProperty<EnumerableT>(
       this MemberExpression propertyExpression,
       ParameterExpression listParameter)
    {
        MethodInfo maxMethod = typeof(Enumerable)
            .GetMethods()
            .First(method => method.Name == nameof(Enumerable.Max) && method.ReturnType.IsGenericParameter && method.GetGenericArguments().Length == 2 && method.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(EnumerableT), propertyExpression.Member.GetUnderlyingType());

        return Expression.Call(
            null,
            maxMethod,
            listParameter,
            Expression.Lambda(propertyExpression, propertyExpression.Expression as ParameterExpression))/*.ToReturnType(typeof(object))*/;
    }

    public static Expression GetMaxForProperty<EnumerableT>(
       this PropertyInfo property,
       ParameterExpression listParameter,
       ParameterExpression objectParameter)
    {
        MethodInfo maxMethod = typeof(Enumerable)
            .GetMethods()
            .First(method => method.Name == nameof(Enumerable.Max) && method.ReturnType.IsGenericParameter && method.GetParameters().Length == 2 && method.GetGenericArguments().Length == 2)
            .MakeGenericMethod(typeof(EnumerableT), property.PropertyType);

        return Expression.Call(
            null,
            maxMethod,
            listParameter,
            Expression.Lambda(Expression.Property(objectParameter, property.Name), objectParameter))/*.ToReturnType(typeof(object))*/;
    }

    public static Expression GetMinForProperty<EnumerableT>(
       this MemberExpression propertyExpression,
       ParameterExpression listParameter)
    {
        MethodInfo MinMethod = typeof(Enumerable)
            .GetMethods()
            .First(method => method.Name == nameof(Enumerable.Min) && method.ReturnType.IsGenericParameter && method.GetParameters().Length == 2 && method.GetGenericArguments().Length == 2)
            .MakeGenericMethod(typeof(EnumerableT), propertyExpression.Member.GetUnderlyingType());

        return Expression.Call(
            null,
            MinMethod,
            listParameter,
            Expression.Lambda(propertyExpression, propertyExpression.Expression as ParameterExpression))/*.ToReturnType(typeof(object))*/;
    }

    public static Expression GetMinForProperty<EnumerableT>(
      this PropertyInfo property,
      ParameterExpression listParameter,
      ParameterExpression objectParameter)
    {
        MethodInfo MinMethod = typeof(Enumerable)
            .GetMethods()
            .First(method => method.Name == nameof(Enumerable.Min) && method.ReturnType.IsGenericParameter && method.GetParameters().Length == 2 && method.GetGenericArguments().Length == 2)
            .MakeGenericMethod(typeof(EnumerableT), property.PropertyType);

        return Expression.Call(
            null,
            MinMethod,
            listParameter,
            Expression.Lambda(Expression.Property(objectParameter, property.Name), objectParameter))/*.ToReturnType(typeof(object))*/;
    }

    public static Expression GetCountForList<EnumerableT>(this ParameterExpression listParameter)
    {
        MethodInfo countMethod = typeof(Enumerable)
           .GetMethods()
           .First(method => method.Name == nameof(Enumerable.Count) && method.GetParameters().Length == 1)
           .MakeGenericMethod(typeof(EnumerableT));

        return Expression.Call(null, countMethod, listParameter);
    }

    public static Expression GetSumForList<EnumerableT>(this ParameterExpression listParameter, Expression<Func<EnumerableT, double>> Selector = null)
    {
        MethodInfo sumMethod = typeof(Enumerable)
             .GetMethods()
             .First(method => method.Name == nameof(Enumerable.Sum) && method.ReturnType == typeof(double) && method.GetParameters().Length == 2)
             .MakeGenericMethod(typeof(EnumerableT));

        return Expression.Call(null, sumMethod, listParameter, Selector);
    }

    public static Expression GetAverageForList<EnumerableT>(this ParameterExpression listParameter, Expression<Func<EnumerableT, double>> Selector = null)
    {
        MethodInfo AverageMethod = typeof(Enumerable)
             .GetMethods()
             .First(method => method.Name == nameof(Enumerable.Average) && method.ReturnType == typeof(double) && method.GetParameters().Length == 2)
             .MakeGenericMethod(typeof(EnumerableT));

        return Expression.Call(null, AverageMethod, listParameter, Selector);
    }
}
