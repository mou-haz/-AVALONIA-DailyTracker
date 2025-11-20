using DailyTracker.MVVM.Base.DerivedModels.ViewWrapper;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers;
using DailyTracker.MVVM.Base.ViewModels.List.Helpers.ListItemsSource.SourcesWithIndexMonitor;

namespace DailyTracker;

public abstract class VirtualizingSource<TModel, TEntity> : AsyncIncrementalSource<TModel, TEntity>,
    IDataGridAsyncSourceAdapter<TModel, TEntity>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    private readonly IDispatcherService _dispatcherService;
    private readonly SourceWithIndexMonitor<TModel, TEntity> _itemsImpl;

    private readonly WeakEventListener<VirtualizingSource<TModel, TEntity>, object, NotifyCollectionChangedEventArgs>
        _weakListener;

    public VirtualizingSource(IDispatcherService dispatcherService, IMessenger messenger,
        ModelItemsSource<TModel, TEntity> itemsLoader)
        : base(itemsLoader, messenger, 30)
    {
        _dispatcherService = dispatcherService;
        _itemsImpl = new SourceWithIndexMonitor<TModel, TEntity>(itemsLoader);

        _weakListener = new(this)
        {
            OnEventAction = async (instance, _, args) =>
            {
                var _sourceCasted = instance._itemsImpl;

                await instance._dispatcherService.InvokeAsync(() => instance.NotifyCollectionChanged(args));
                instance.NotifyItemsLoaded(_sourceCasted.Count);
                instance.HasMoreItems = _sourceCasted.HasMoreItems;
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

    public override Task LoadPageAsync(int page = 15, CancellationToken cancellationToken = default) =>
        _itemsImpl.LoadPageAsync(page, cancellationToken);

    protected override void ClearItems()
    {
        _itemsImpl.Clear();
    }

    protected override TModel GetAt(Index index) => _itemsImpl[index];

    protected override void Update(int index, TModel newItem) => _itemsImpl[index] = newItem;

    protected override void AddNewItems(IEnumerable<TModel> enumerable) => _itemsImpl.AddRange(enumerable);

    protected override void Insert(int index, TModel newItem) => _itemsImpl.Insert(index, newItem);

    public override void Remove(Predicate<TModel> filter)
    {
        _itemsImpl.Remove(filter);
    }

    public override int FirstIndex(Predicate<TModel> filter)
    {
        return _itemsImpl.FindFirstIndex(filter);
    }

    public override void Replace(int index, TModel newModel)
    {
        _itemsImpl[index] = newModel;
    }
}