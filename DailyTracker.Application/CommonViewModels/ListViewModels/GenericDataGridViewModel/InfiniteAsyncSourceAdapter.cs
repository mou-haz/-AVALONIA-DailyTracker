using System.Collections;
//using DevExpress.WinUI.Grid;

namespace DailyTracker.Application.ViewModels;

//public sealed partial class InfiniteAsyncSourceAdapter<TModel, TEntity> : IInfiniteAsyncSourceAdapter<TModel, TEntity>
//    where TModel : BaseEntityViewWrapper<TEntity>, new()
//    where TEntity : class, IBaseEntity
//{
//    public event EventHandler<ItemsLoadedEvent> ItemsLoaded;
    
//    private readonly IMediator _mediator;
//    private const int pageSize = 30;

//    public InfiniteAsyncSource Items { get; }
    
//    IEnumerable IInfiniteAsyncSourceAdapter<TModel, TEntity>.Items => Items;

//    public Expression<Func<TEntity, bool>> Filter { get; private set; }
//    public InfiniteAsyncSourceAdapter(IMediator mediator)
//    {
//        _mediator = mediator;

//        Items = new InfiniteAsyncSource()
//        {
//            ElementType = typeof(TModel),
//        };

//        Items.FetchRows += (object o, FetchRowsAsyncEventArgs e) =>
//        {
//            e.Result = GetRowsAsync(o, e);
//            ItemsLoaded?.Invoke(this, new(e.Skip + pageSize));
//        };

//        Items.GetUniqueValues += (o, e) => e.Result = GetUniqueValuesAsync(e.PropertyName);

//        Items.GetTotalSummaries += (o, e) => e.Result = GetTotalSummariesAsync(e);
//    }

//    private async Task<FetchRowsResult> GetRowsAsync(object o, FetchRowsAsyncEventArgs e)
//    {
//        var sortClause = e.SortOrder?.GetAsOrderExpressions<TEntity>();

//        var collection = _mediator.CreateStream(
//            new GetEntitiesAsStreamQuery<TEntity,TModel>(
//                new SelectorRequestConfig<TEntity, TModel>(
//                    Select: _ => new TModel().UpdateSource(_) as TModel,
//                    Where: GetFilter(e.Filter?.GetAsFilterExpressions<TEntity>()),
//                    OrderBy: sortClause?.OrderBy,
//                    OrderByDesc:sortClause?.OrderByDescending,
//                    Skip:e.Skip,
//                    Take:pageSize),false),
//            e.CancellationToken);

//        return new FetchRowsResult(
//            await collection.ToArrayAsync(e.CancellationToken).ConfigureAwait(false),
//            hasMoreRows: await collection.CountAsync(e.CancellationToken).ConfigureAwait(false) == pageSize);
//    }

//    private Expression<Func<TEntity, bool>> GetFilter(Expression<Func<TEntity, bool>> GridInternalFilter = null)
//    {
//        var _queryFilter = Filter;

//        if (GridInternalFilter is null)
//        {
//            return _queryFilter;
//        }
        
//        if (_queryFilter is null)
//        {
//            _queryFilter = GridInternalFilter;
//        }
//        else
//        {
//            _queryFilter = _queryFilter.AndAlso(GridInternalFilter);
//        }

//        return _queryFilter;
//    }

//    public async Task<object[]> GetUniqueValuesAsync(string PropName)
//    {
//        var parameter = Expression.Parameter(typeof(TEntity));
//        var member = Expression.Property(parameter, PropName).ToReturnType(typeof(object));

//        return
//            await _mediator.CreateStream(
//            new GetEntitiesAsStreamQuery<TEntity, object>(
//                new SelectorRequestConfig<TEntity, object>(Select: Expression.Lambda<Func<TEntity, object>>(member, parameter)), true))
//            .ToArrayAsync()
//            .ConfigureAwait(false);
//    }

//    private async Task<object[]> GetTotalSummariesAsync(GetSummariesAsyncEventArgs e)
//    {
//        var parameter = Expression.Parameter(typeof(TEntity));

//        try
//        {
//            var result = new object[e.Summaries.Length];
//            for (var counter = 0; counter < e.Summaries.Length; counter++)
//            {
//                var member = Expression.Property(parameter, e.Summaries[counter].PropertyName).ToReturnType(typeof(object));

//                var items =
//                    await _mediator.CreateStream(
//                        new GetEntitiesAsStreamQuery<TEntity, object>(
//                            new SelectorRequestConfig<TEntity, object>(
//                                Select: Expression.Lambda<Func<TEntity, object>>(member, parameter),
//                                Where: GetFilter()), true),
//                        e.CancellationToken)
//                    .ToArrayAsync(e.CancellationToken)
//                    .ConfigureAwait(false);

//                result[counter] = SummariesHelper.HandleSummary(items, e.Summaries[counter].SummaryType);
//            }

//            return result;
//        }
//        catch (Exception) { throw new Exception("Get total summaries error"); }
//    }

//    public void RefreshRows()
//    {
//        Items.RefreshRows();
//    }

//    public void UpdateSummaries()
//    {
//        Items.UpdateSummaries();
//    }
    
//    public void UpdateFilter(Expression<Func<TEntity, bool>> Filter)
//    {
//        this.Filter = Filter;
//    }

//    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default)
//    {
//        return await _mediator.Send(
//            new GetEntitiesCountQuery<TEntity>(
//                new BaseRequestConfig<TEntity>(Where: GetFilter())),
//            cancellationToken)
//            .ConfigureAwait(false);
//    }

//    public async Task DeleteItemsAsync(IEnumerable<TModel> toDeleteItems,CancellationToken cancellationToken = default)
//    {
//        await _mediator.Send(
//            new DeleteEntitiesCommand<TEntity>(
//                toDeleteItems.Select(_ => _.GetBaseEntity())),
//            cancellationToken)
//            .ConfigureAwait(false);
//    }
//}
