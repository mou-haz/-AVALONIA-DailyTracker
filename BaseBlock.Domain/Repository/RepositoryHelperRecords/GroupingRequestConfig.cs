using System.Linq.Expressions;

namespace DailyTracker.Base.Domain.Repository;

public sealed record GroupingRequestConfig<TEntity, TGroup, TResult>
    (Expression<Func<TEntity, TGroup>> GroupBy,
     Expression<Func<IGrouping<TGroup, TEntity>, TResult>> GroupResultSelect,
     Expression<Func<IGrouping<TGroup, TEntity>, bool>> GroupResultWhere = null,
     List<Expression<Func<IGrouping<TGroup, TEntity>, object>>> GroupResultOrderBy = null,
     List<Expression<Func<IGrouping<TGroup, TEntity>, object>>> GroupResultOrderByDesc = null,
     Expression<Func<TEntity, TResult>> Select = null,
     Expression<Func<TEntity, bool>> Where = null,
     List<Expression<Func<TEntity, object>>> OrderBy = null,
     List<Expression<Func<TEntity, object>>> OrderByDesc = null,
     int? Skip = null,
     int? Take = null,
     AdditionalConfig<TEntity> AdditionalConfig = null)
    : SelectorRequestConfig<TEntity, TResult>(Select,Where, OrderBy, OrderByDesc, Skip, Take, AdditionalConfig);