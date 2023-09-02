using System.Linq.Expressions;

namespace DailyTracker.Domain.Repositories;

public sealed class PropertyCallExpressions<TEntity> where TEntity : IBaseEntity
{
    public readonly IDictionary<LambdaExpression, Expression> propertyCallExpressions = new Dictionary<LambdaExpression, Expression>();
    public PropertyCallExpressions<TEntity> AddPropertyCall<TProp>(Expression<Func<TEntity, TProp>> PropCall, TProp Value)
    {
        AddPropertyCall(
            PropCall, 
            Expression.Lambda<Func<TEntity,TProp>>(Expression.Constant(Value,typeof(TProp)), Expression.Parameter(typeof(TEntity))));
        return this;
    }
    public PropertyCallExpressions<TEntity> AddPropertyCall<TProp>(Expression<Func<TEntity, TProp>> PropCall, Expression<Func<TEntity,TProp>> ValueExpression)
    {
        propertyCallExpressions.Add(PropCall, ValueExpression);
        return this;
    }
}