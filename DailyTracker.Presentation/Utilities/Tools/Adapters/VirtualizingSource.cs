using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Base.Application.DerivedModels.ViewWrapper;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.Utilities.ListViewModelHelpers;
using DailyTracker.Base.Domain.Attributes;
using DailyTracker.Base.Domain.Entities.BaseEntity;

namespace DailyTracker;

public abstract class VirtualizingSource<TModel, TEntity> : AsyncIncrementalSource<TModel, TEntity>,
    IDataGridAsyncSourceAdapter<TModel, TEntity>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    private readonly SourceWithIndexMonitor<TModel, TEntity> _itemsImpl;

    private readonly WeakEventListener<VirtualizingSource<TModel, TEntity>, object, NotifyCollectionChangedEventArgs>
        _weakListener;

    public VirtualizingSource(IDispatcherService dispatcherService, ModelItemsSource<TModel, TEntity> itemsLoader)
        : base(itemsLoader)
    {
        _itemsImpl = new SourceWithIndexMonitor<TModel, TEntity>(dispatcherService, itemsLoader);

        _weakListener = new(this)
        {
            OnEventAction = (instance, source, args) =>
            {
                var _sourceCasted = source as SourceWithIndexMonitor<TModel, TEntity>;

                instance.NotifyCollectionChanged(args);
                instance.NotifyItemsLoaded(_sourceCasted.Count);

                instance.HasMoreItems = _sourceCasted.HasMoreItems;

                /*if (_itemsImpl.HasMoreItems && _itemsImpl.Count > 0)
                {
                    //just a discard to trigger the loadMoreItems Worker, since avalonia doesn't call the indexer and just add the collectionChanged args
                    //will keep triggering until no more items
                    _ = _itemsImpl[Math.Max(_itemsImpl.Count - 1,0)];
                }*/
            },
        };

        _itemsImpl.CollectionChanged += _weakListener.OnEvent!;

        Items = GetFlatTreeDataGridSource(_itemsImpl);
    }

    protected abstract IList<TModel> GetFlatTreeDataGridSource(SourceWithIndexMonitor<TModel, TEntity> source);

    ~VirtualizingSource()
    {
        _itemsImpl.CollectionChanged -= _weakListener.OnEvent!;
    }

    public override Task LoadPageAsync(int _pageSize = 15, CancellationToken cancellationToken = default) =>
        _itemsImpl.LoadPageAsync(_pageSize, cancellationToken);

    protected override void ClearItems()
    {
        _itemsImpl.Clear();
    }

    public ValueTask<double?> GetMaxAsync(string propertyName, CancellationToken cancellationToken)
    {
        return _itemsLoader.GetMaxAsync(propertyName, cancellationToken);
    }

    public ValueTask<double?> GetMinAsync(string propertyName, CancellationToken cancellationToken)
    {
        return _itemsLoader.GetMinAsync(propertyName, cancellationToken);
    }

    public ValueTask<double?> GetSumAsync(string propertyName, CancellationToken cancellationToken)
    {
        return _itemsLoader.GetSumAsync(propertyName, cancellationToken);
    }

    public ValueTask<double?> GetAverageAsync(string propertyName, CancellationToken cancellationToken)
    {
        return _itemsLoader.GetAverageAsync(propertyName, cancellationToken);
    }
}