using System.Collections;
using System.Linq.Expressions;
using DailyTracker.Base.Application.Models;

namespace DailyTracker.Base.Application.ViewModels;
public interface IInfiniteAsyncSourceAdapter<TModel, TEntity> 
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    event EventHandler<ItemsLoadedEvent> ItemsLoaded;

    IEnumerable Items { get; }

    void RefreshRows();
    void UpdateSummaries();
    void UpdateFilter(Expression<Func<TEntity, bool>> Filter);

    Task DeleteItemsAsync(IEnumerable<TModel> toDeleteItems, CancellationToken cancellationToken = default);

    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<object[]> GetUniqueValuesAsync(string PropName);
}