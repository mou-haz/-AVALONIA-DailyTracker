using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    protected List<TEntity> CheckRecrusive(List<TEntity> flatList)
    {
        List<TEntity> topRoots = flatList;

        if (typeof(IHaveMany<TEntity>).IsAssignableFrom(typeof(TEntity)) && typeof(IHaveOne<TEntity>).IsAssignableFrom(typeof(TEntity)))
        {
            topRoots = flatList.Where(_ => ((IHaveOne<TEntity>)_).GetParentId() == null).ToList();
            GetAsRecrusiveTreeRoots(topRoots, flatList);
        }

        return topRoots;
    }

    //TODO: compare with 2
    protected void GetAsRecrusiveTreeRoots(ICollection<TEntity> topRoots, IEnumerable<TEntity> flatList)
    {
        foreach (var parent in topRoots.Cast<IHaveMany<TEntity>>())
        {
            parent.Children = flatList.Where(_ => ((IHaveOne<TEntity>)_).GetParentId() == parent.Id).ToList();

            if (parent.Children.Count > 0)
            {
                GetAsRecrusiveTreeRoots(parent.Children, flatList);
            }
        }
    }
    //TODO: compare with 1
    protected void GetAsRecrusiveTreeRoots2(ICollection<TEntity> flatList)
    {
        while (GetNodeTreeFromFlatList(flatList)) { }

        bool GetNodeTreeFromFlatList(ICollection<TEntity> flatList)
        {
            var lowestChildrenWithNoMoreChildren = flatList
                        .Where(parent => !flatList.Any(_ => ((IHaveOne<TEntity>)_).GetParentId() == parent.Id));

            var result = false;
            foreach (var child in lowestChildrenWithNoMoreChildren)
            {
                if (flatList.Single(_ => _.Id == ((IHaveOne<TEntity>)child).GetParentId()) is not IHaveMany<TEntity> _parent)
                {
                    continue;
                }

                result = true;
                _parent.AddChild(child);

                flatList.Remove(child);
            }

            return result;
        }
    }

    protected async Task PopulateChildrenListFromModel<Child>(
        List<Child> childrenList,
        IHaveMany<Child> parentItem,
        Action<object, object> childAction,
        GenericActsInfo genericActsInfo,
        CancellationToken cancellationToken = default) where Child : class, IHaveOne<TEntity>
    {
        var _tempChildren = parentItem.Children;

        if (_tempChildren.SafeCount() == 0 && genericActsInfo.lazyLoad)
        {
            _tempChildren =
                await GetChildren(
                    parentItem,
                    genericActsInfo.genericActs as IEntityRepository<Child>)
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
        }

        if (_tempChildren.SafeCount() == 0)
        {
            return;
        }

        if (childAction != null)
        {
            foreach (var child in _tempChildren)
            {
                childAction(child, parentItem.Id);
            }
        }

        childrenList.AddRange(_tempChildren);
    }
}