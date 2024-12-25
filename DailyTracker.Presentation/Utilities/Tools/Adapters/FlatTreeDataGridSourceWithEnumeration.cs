using System.Runtime.InteropServices;
using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Base.Application.DerivedModels.ViewWrapper;
using DailyTracker.Base.Application.Extensions;
using DailyTracker.Base.Application.Utilities.ListViewModelHelpers;
using DailyTracker.Base.Domain.Entities.BaseEntity;

namespace DailyTracker;

public abstract class FlatTreeDataGridSourceWithEnumeration<TModel, TEntity> :
    FlatTreeDataGridSource<TModel>,
    IList<TModel>,
    ITreeDataGridSource
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    private readonly Dictionary<IColumn, List<string>> _columnPropertyNameDictionary = new();
    private readonly SourceWithIndexMonitor<TModel, TEntity> _itemsSource;

    protected FlatTreeDataGridSourceWithEnumeration(SourceWithIndexMonitor<TModel, TEntity> items) : base(items)
    {
        _itemsSource = items;
        
        if (RowSelection != null)
        {
            RowSelection.SingleSelect = false;
        }
    }

    public IColumn<TModel> RegisterColumn(IColumn<TModel> column, string[] propertyName)
    {
        ref var propName =
            ref CollectionsMarshal.GetValueRefOrAddDefault(_columnPropertyNameDictionary, column, out var exists);

        if (!exists)
        {
            propName = [];
        }
        
        propName.AddRange(propertyName);
        return column;
    }

    bool ITreeDataGridSource.SortBy(IColumn? column, ListSortDirection direction)
    {
        ref var propertyNames =
            ref CollectionsMarshal.GetValueRefOrAddDefault(_columnPropertyNameDictionary, column, out var exists);

        if (!exists)
        {
            return true;
        }

        var paramExp = Expression.Parameter(typeof(TEntity));
        var propExpressions = propertyNames.Select(
            property => Expression.Lambda<Func<TEntity, object>>(
                Expression.Property(paramExp, property).ToReturnType<object>(),
                paramExp))
            .ToList();

        var orderExpressions = direction switch
        {
            ListSortDirection.Descending => new OrderExpressions<TEntity>(null, propExpressions),
            ListSortDirection.Ascending => new OrderExpressions<TEntity>(propExpressions, null),
            _ => null
        };
        
        _itemsSource.UpdateSorter(orderExpressions);
        
        foreach (var c in Columns)
            c.SortDirection = c == column ? direction : null;

        _ = _itemsSource.RefreshAsync(default);
        /*
         if (column is IColumn<TModel> typedColumn)
            {
                if (!Columns.Contains(typedColumn))
                    return true;

                var comparer = typedColumn.GetComparison(direction);

                if (comparer is not null)
                {
                    _comparer = comparer is not null ? new FuncComparer<TModel>(comparer) : null;
                    _rows?.Sort(_comparer);
                    Sorted?.Invoke();
                    foreach (var c in Columns)
                        c.SortDirection = c == column ? direction : null;
                }
                return true;
            }

            return false;
         */
        return true;
    }

    public TModel this[int index]
    {
        get => _itemsSource[index];
        set => throw new NotImplementedException();
    }

    public int Count => _itemsSource.Count;

    public bool IsReadOnly => _itemsSource.IsReadOnly;

    public void Add(TModel item) => _itemsSource.Add(item);
    public void Clear() => _itemsSource.Clear();
    public bool Contains(TModel item) => _itemsSource.Contains(item);
    public void CopyTo(TModel[] array, int arrayIndex) => _itemsSource.CopyTo(array, arrayIndex);

    public IEnumerator<TModel> GetEnumerator() => ((IEnumerable<TModel>)_itemsSource).GetEnumerator();
    public int IndexOf(TModel item) => _itemsSource.IndexOf(item);
    public void Insert(int index, TModel item) => _itemsSource.Insert(index, item);
    public bool Remove(TModel item) => _itemsSource.Remove(item);
    public void RemoveAt(int index) => _itemsSource.RemoveAt(index);
    IEnumerator IEnumerable.GetEnumerator() => _itemsSource.GetEnumerator();
}