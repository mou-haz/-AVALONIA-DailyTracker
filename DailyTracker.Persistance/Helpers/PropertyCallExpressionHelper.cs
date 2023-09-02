using DailyTracker.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Query;

namespace DailyTracker.Persistance;

public static class PropertyCallExpressionHelper
{
    public static MethodCallExpression GetSetPropertyExpressionsAsCall<TEntity>(
        this PropertyCallExpressions<TEntity> propCallExpressionCollection,
        ParameterExpression paramExpression) where TEntity : IBaseEntity
    {
        if (CantGetPropertyExpression())
        {
            return default;
        }

        var _firstPair = propCallExpressionCollection.propertyCallExpressions.First();
        var propertySetExpressions = UpdatePropertySetExpressions(paramExpression, _firstPair.Key, _firstPair.Value);

        foreach (var _currentPair in propCallExpressionCollection.propertyCallExpressions.Skip(1))
        {
            propertySetExpressions = UpdatePropertySetExpressions(propertySetExpressions, _currentPair.Key, _currentPair.Value);
        }

        return propertySetExpressions;

        MethodCallExpression UpdatePropertySetExpressions(Expression param, LambdaExpression propCall, Expression value)
        {
            return Expression.Call(
               param,
               nameof(SetPropertyCalls<TEntity>.SetProperty),
               new[] { propCall.Body.Type },
               propCall,
               value);
        }

        bool CantGetPropertyExpression()
        {
            return paramExpression.Type != typeof(SetPropertyCalls<TEntity>)
                        || propCallExpressionCollection.propertyCallExpressions.Count == 0;
        }
    }
}