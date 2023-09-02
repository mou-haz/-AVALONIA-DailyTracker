using DailyTracker.Base.Domain.Helpers;
using DailyTracker.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Query;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    public virtual BulkConfig GetUpdateConfig()
    {
        return autoGeneratePrimaryColumn ?
            new BulkConfig()
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = true
            } : null;
    }

    public async virtual Task Update(TEntity newModel, CancellationToken cancellationToken = default)
    {
        await Update(new[] { newModel }, cancellationToken).ConfigureAwait(false);
        ////not work for whole graph

        //DbSet.Update(newModel);
        //await DbSource.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async virtual Task Update(BaseRequestConfig<TEntity> baseRequestConfig, PropertyCallExpressions<TEntity> PropertyCalls, CancellationToken cancellationToken = default)
    {
        var paramExpression = Expression.Parameter(typeof(SetPropertyCalls<TEntity>));

        await GetAll(baseRequestConfig)
            .IgnoreAutoIncludes()
            .ExecuteUpdateAsync(
            Expression.Lambda<Func<SetPropertyCalls<TEntity>, SetPropertyCalls<TEntity>>>(
                PropertyCalls.GetSetPropertyExpressionsAsCall(paramExpression),
                paramExpression)
            , cancellationToken)
            .ConfigureAwait(false);
    }

    public async virtual Task Update(IEnumerable<TEntity> toUpdateModels,/* Action<TEntity> UpdateAction = null,*/ CancellationToken cancellationToken = default)
    {
        var toUpdateList = toUpdateModels.ToList();
        var typeChildrenDictionary = UpdateModelAndGetTypeChildrenDictionary(toUpdateList, null/*UpdateAction*/);

        await DbSource.BulkUpdateAsync(
            entities: toUpdateList,
            bulkConfig: GetUpdateConfig(),
            cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        var syncChildrenMethod = GetType().GetMethod(nameof(SyncChildrenObjects), BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var childTypeList in _childActs)
        {
            var toUpdate = typeChildrenDictionary[childTypeList.Key];

            await ((Task)syncChildrenMethod
                .MakeGenericMethod(childTypeList.Key)
                .Invoke(this, new object[] { toUpdate, _childActs[childTypeList.Key].genericActs, toUpdateList.Select(_ => _.Id as long?).ToList(), cancellationToken }))
                .ConfigureAwait(false);
        }
    }

    private Dictionary<Type, List<object>> UpdateModelAndGetTypeChildrenDictionary(IList<TEntity> toUpdateList, Action<TEntity> UpdateAction)
    {
        Dictionary<Type, List<object>> typeChildrenDictionary = new();

        var emptyAction = Extensions.EmptyAction<TEntity>();
        var childrenPopulaters =
            _childActs
            .Select(childTypeAct =>
            {
                typeChildrenDictionary.Add(childTypeAct.Key, new List<object>());

                return (Action<TEntity>)(_ =>
                {
                    var tempChildren = childTypeAct.Value.childrenGetter(_);

                    if (tempChildren == null || !tempChildren.Any())
                    {
                        return;
                    }

                    typeChildrenDictionary[childTypeAct.Key].AddRange(tempChildren);
                });
            })
            .Aggregate(UpdateAction ?? emptyAction, (act1, act2) => act1 + act2);

        if (childrenPopulaters != emptyAction)
        {
            foreach (var item in toUpdateList)
            {
                childrenPopulaters(item);
            }
        }

        return typeChildrenDictionary;
    }

    protected async Task SyncChildrenObjects<Child>(IEnumerable newChildren, IEntityRepository<Child> ChildActs, List<long?> parent_ids, CancellationToken cancellationToken)
        where Child : class, IHaveOne<TEntity>
    {
        await ChildActs.SyncWithModels(
            toPersistEntities: newChildren.Cast<Child>(),
            
            currentEntitiesFilter:
            _ => parent_ids.Contains(_.GetParentId()),

            mode: SyncMode.FullSync,
            
            cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}