using System.Linq.Expressions;

namespace DailyTracker.Base.Domain.Repository;

public enum ShortcutInclusionConfig
{
    TreeList,
    FlatList,
    NotInclude
}

public record BaseRequestConfig<TEntity>(
    Expression<Func<TEntity, bool>> Where = null,
    List<Expression<Func<TEntity, object>>> OrderBy = null,
    List<Expression<Func<TEntity, object>>> OrderByDesc = null,
    int? Skip = null,
    int? Take = null,
    AdditionalConfig<TEntity> AdditionalConfig = null);