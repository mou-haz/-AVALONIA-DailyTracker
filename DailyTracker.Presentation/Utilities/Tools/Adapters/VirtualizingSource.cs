using System.Collections.Specialized;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using Avalonia.Markup.Xaml.MarkupExtensions;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels.ListViewModelHelpers.ListItemsSource.ModelItemsSource;
using DailyTracker.Base.Application.Services.DispatcherService;
using DailyTracker.Base.Application.UtilityRecords;
using DailyTracker.Base.Domain.Attributes;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Base.Domain.Entities;
using DailyTracker.Base.Domain.Entities.BaseEntity;

namespace DailyTracker;
public sealed class VirtualizingSource<TModel, TEntity> : AsyncIncrementalSource<TModel, TEntity>
    where TModel : BaseEntityViewWrapper<TEntity>, new()
    where TEntity : class, IBaseEntity
{
    private readonly SourceWithIndexMonitor<TModel, TEntity> _itemsImpl;
    public VirtualizingSource(IDispatcherService dispatcherService, ModelItemsSource<TModel, TEntity> itemsLoader)
        : base(itemsLoader)
    {
        _itemsImpl = new SourceWithIndexMonitor<TModel, TEntity>(dispatcherService, itemsLoader);

        var _weakListener = new WeakEventListener<VirtualizingSource<TModel, TEntity>, object, NotifyCollectionChangedEventArgs>(this)
        {
            OnEventAction = (instance, source, args) =>
            {
                NotifyCollectionChanged(args);
                NotifyItemsLoaded(_itemsImpl.Count);

                HasMoreItems = _itemsImpl.HasMoreItems;

                /*if (_itemsImpl.HasMoreItems && _itemsImpl.Count > 0)
                {
                    //just a discard to trigger the loadMoreItems Worker, since avalonia doesn't call the indexer and just add the collectionChanged args
                    //will keep triggering until no more items
                    _ = _itemsImpl[Math.Max(_itemsImpl.Count - 1,0)];
                }*/
            },
            OnDetachAction = (weakEventListener) => _itemsImpl.CollectionChanged -= weakEventListener.OnEvent!,
        };

        _itemsImpl.CollectionChanged += _weakListener.OnEvent!;

        Items = new FlatTreeDataGridSourceWithEnumeration(_itemsImpl);
    }

    public override Task LoadPageAsync(int _pageSize = 15, CancellationToken cancellationToken = default) => _itemsImpl.LoadPageAsync(_pageSize, cancellationToken);

    protected override void ClearItems()
    {
        _itemsImpl.Clear();
    }

    public sealed class FlatTreeDataGridSourceWithEnumeration : FlatTreeDataGridSource<TModel>, IList<TModel>
    {
        private readonly IList<TModel> itemsImpl;

        public FlatTreeDataGridSourceWithEnumeration(IList<TModel> items) : base(items)
        {
            itemsImpl = items;

            var paramExpression = Expression.Parameter(typeof(TModel));

            foreach (var property in typeof(TEntity).GetProperties()
                         .Where(_ => _.GetAttribute<DisplayAttribute>(false) is not null).ToList())
            {
                IColumn<TModel> toAddColumn = property.PropertyType switch
                {
                    var e when e.SafeEquals(typeof(bool)) => new CheckBoxColumn<TModel>(
                        new TextBlock()
                        {
                            Text = property.GetPropertyDisplayName(),
                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                            TextAlignment = TextAlignment.Center
                        },

                        Expression.Lambda<Func<TModel, bool>>(
                            Expression.Property(
                                Expression.Call(paramExpression, nameof(BaseEntityViewWrapper<TEntity>.GetBaseEntity),
                                    Type.EmptyTypes),
                                property)
                            , paramExpression),
                        null,
                        GridLength.Auto),

                    _ => new TextColumn<TModel, object?>(
                        new TextBlock()
                        {
                            Text = property.GetPropertyDisplayName(),
                            HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Center,
                            TextAlignment = TextAlignment.Center
                        },
                        Expression.Lambda<Func<TModel, object?>>(
                            Expression.Convert(Expression.Property(
                                Expression.Call(paramExpression, nameof(BaseEntityViewWrapper<TEntity>.GetBaseEntity),
                                    Type.EmptyTypes),
                                property), typeof(object))
                            , paramExpression),
                        GridLength.Auto,
                        new()
                        {
                            IsTextSearchEnabled = true,
                            TextWrapping = TextWrapping.Wrap,
                            TextTrimming = TextTrimming.CharacterEllipsis,
                            MaxWidth = new(750),
                        })
                };

                Columns.Add(toAddColumn);
            }
        }

        public TModel this[int index] { get => itemsImpl[index]; set => throw new NotImplementedException(); }

        public int Count => itemsImpl.Count;

        public bool IsReadOnly => itemsImpl.IsReadOnly;

        public void Add(TModel item) => itemsImpl.Add(item);
        public void Clear() => itemsImpl.Clear();
        public bool Contains(TModel item) => itemsImpl.Contains(item);
        public void CopyTo(TModel[] array, int arrayIndex) => itemsImpl.CopyTo(array, arrayIndex);

        public IEnumerator<TModel> GetEnumerator() => itemsImpl.GetEnumerator();
        public int IndexOf(TModel item) => itemsImpl.IndexOf(item);
        public void Insert(int index, TModel item) => itemsImpl.Insert(index, item);
        public bool Remove(TModel item) => itemsImpl.Remove(item);
        public void RemoveAt(int index) => itemsImpl.RemoveAt(index);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}