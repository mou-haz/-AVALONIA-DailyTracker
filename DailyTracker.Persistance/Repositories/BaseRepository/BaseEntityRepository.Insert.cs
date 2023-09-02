using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    public virtual BulkConfig GetInsertConfig()
    {
        return autoGeneratePrimaryColumn
            ? new BulkConfig()
            {
                PreserveInsertOrder = true,
                SetOutputIdentity = true
            }
            : null;
    }

    public async virtual Task<long> Insert(TEntity model, CancellationToken cancellationToken = default)
    {
        var insertedEntity = await DbSet.AddAsync(model, cancellationToken);
        await DbSource.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return insertedEntity.Entity.Id;
    }

    public async virtual Task Insert(IEnumerable<TEntity> models, CancellationToken cancellationToken = default)
    {
        var toInsertList = models.ToList();

        await DbSource.BulkInsertAsync(
            entities: toInsertList,
            bulkConfig: GetInsertConfig(),
            cancellationToken: cancellationToken)
            .ConfigureAwait(false);

        await InsertChildObjects(toInsertList, cancellationToken).ConfigureAwait(false);
    }

    protected async virtual Task InsertChildObjects(IEnumerable<TEntity> InsertedParents, CancellationToken cancellationToken)
    {
        var _callChildrenInsertionMethod = GetType().GetMethod(nameof(CallChildrenActInsert), BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var childTypeModelActPair in _childActs)
        {
            var toInsert = InsertedParents.SelectMany(_ =>
            {
                var tempChildren = childTypeModelActPair.Value.childrenGetter(_);

                if (tempChildren == null)
                {
                    return Enumerable.Empty<BaseEntity>();
                }

                if (autoGeneratePrimaryColumn)
                {
                    tempChildren = tempChildren.Select(child => { ((IHaveOne<TEntity>)child).SetParentId(_.Id); return child; });
                }

                return tempChildren;
            });

            if (toInsert?.Any() ?? false)
            {
                await ((Task)_callChildrenInsertionMethod.MakeGenericMethod(childTypeModelActPair.Key)
                    .Invoke(this, new object[] { toInsert, childTypeModelActPair.Value.genericActs, cancellationToken }))
                    .ConfigureAwait(false);
            }
        }
    }

    protected async Task CallChildrenActInsert<Child>(IEnumerable toInsertChildren, IEntityRepository<Child> childActs, CancellationToken cancellationToken) where Child : BaseEntity
        => await childActs.Insert(toInsertChildren.Cast<Child>(), cancellationToken).ConfigureAwait(false);

    //very slow, but include whole graph
    public async virtual Task InsertTest2(IEnumerable<TEntity> models, CancellationToken cancellationToken = default)
    {
        await DbSet.AddRangeAsync(
            entities: models,
            cancellationToken: cancellationToken);

        await DbSource.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        DbSource.ChangeTracker.Clear();
    }
}