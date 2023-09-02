using CommunityToolkit.Common.Collections;

namespace DailyTracker.Application.ViewModels;

public class ModelItemsSource<TModel, TEntity> : IIncrementalSource<TModel>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    protected readonly IMediator _mediator;
    protected Expression<Func<TEntity, bool>> _filter;
    public ModelItemsSource(IMediator mediator) => _mediator = mediator;

    public async virtual Task<IEnumerable<TModel>> GetPagedItemsAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        return await Task.Run(() => _mediator.CreateStream(new GetEntitiesAsStreamQuery<TEntity,TModel>(
            new SelectorRequestConfig<TEntity, TModel>(
                Select: _ => new TModel().UpdateSource(_) as TModel,
                Where: _filter,
                Skip: pageIndex * pageSize,
                Take: pageSize),
            false),
                cancellationToken)
            .ToEnumerable())
            .ConfigureAwait(false);
    }

    public async Task<int> GetTotalCount(CancellationToken cancellationToken)
    {
        return await _mediator.Send(
            new GetEntitiesCountQuery<TEntity>(
                new BaseRequestConfig<TEntity>(
                    Where:_filter)),
            cancellationToken)
            .ConfigureAwait(false);
    }

    public void UpdateFilter(Expression<Func<TEntity, bool>> FilterExpression)
    {
        _filter = FilterExpression;
    }
}

public sealed class TodoModelsItemsSource : ModelItemsSource<TodoModel, TodoEntity>
{
    public TodoModelsItemsSource(IMediator mediator) : base(mediator)
    {
    }

    public async override Task<IEnumerable<TodoModel>> GetPagedItemsAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        return await Task.Run(() => _mediator.CreateStream(new GetEntitiesAsStreamQuery<TodoEntity, TodoModel>(
            new SelectorRequestConfig<TodoEntity, TodoModel>(
                Select: _ => new TodoModel().UpdateSource(_) as TodoModel,
                Where: _filter,
                Skip: pageIndex * pageSize,
                Take: pageSize,
                AdditionalConfig:new TodoAdditionalConfig(true)),
            false),
                cancellationToken)
            .ToEnumerable())
            .ConfigureAwait(false);
    }
}

public sealed class FinanceModelsItemsSource : ModelItemsSource<FinanceModel, FinanceEntity>
{
    public FinanceModelsItemsSource(IMediator mediator) : base(mediator)
    {
    }

    public async override Task<IEnumerable<FinanceModel>> GetPagedItemsAsync(int pageIndex, int pageSize, CancellationToken cancellationToken)
    {
        return await Task.Run(() => _mediator.CreateStream(new GetEntitiesAsStreamQuery<FinanceEntity, FinanceModel>(
            new SelectorRequestConfig<FinanceEntity, FinanceModel>(
                Select: _ => new FinanceModel().UpdateSource(_) as FinanceModel,
                Where: _filter,
                Skip: pageIndex * pageSize,
                Take: pageSize,
                AdditionalConfig: new FinanceAdditionalConfig(true)),
            false),
                cancellationToken)
            .ToEnumerable())
            .ConfigureAwait(false);
    }
}