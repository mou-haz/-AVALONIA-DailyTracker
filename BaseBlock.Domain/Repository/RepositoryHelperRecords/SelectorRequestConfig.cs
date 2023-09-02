using System.Linq.Expressions;

namespace DailyTracker.Base.Domain.Repository;

public record SelectorRequestConfig<TEntity, TResult>
    (Expression<Func<TEntity, TResult>> Select,
    Expression<Func<TEntity, bool>> Where = null,
    List<Expression<Func<TEntity, object>>> OrderBy = null,
    List<Expression<Func<TEntity, object>>> OrderByDesc = null,
    int? Skip = null,
    int? Take = null,
    AdditionalConfig<TEntity> AdditionalConfig = null) : BaseRequestConfig<TEntity>(Where,OrderBy,OrderByDesc,Skip,Take,AdditionalConfig);