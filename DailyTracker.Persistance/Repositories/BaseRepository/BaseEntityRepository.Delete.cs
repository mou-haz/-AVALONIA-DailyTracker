using DailyTracker.Base.Domain.Helpers;

namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    public async virtual Task Delete(TEntity model, bool CascadeDelete = false, CancellationToken cancellationToken = default)
    {
        //provide more control, so u can fore delete children
        await Delete(new[] { model }, CascadeDelete, cancellationToken).ConfigureAwait(false);

        //this just follow the preset rule of nav props, if set to cascade delete will delete and so on
        //DbSet.Remove(model);

        ////if (CascadeDelete)
        ////{
        ////    await HandleChildrenDeletion(new List<TEntity>() { model },CascadeDelete,cancellationToken).ConfigureAwait(false);
        ////}

        //await DbSource.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    public async virtual Task Delete(IEnumerable<TEntity> models, bool CascadeDelete = false, CancellationToken cancellationToken = default)
    {
        //var modelsList = CheckRecrusive(models.ToList());

        if (CascadeDelete)
        {
            await HandleChildrenDeletion(models, CascadeDelete, cancellationToken).ConfigureAwait(false);
        }

        await DbSource.BulkDeleteAsync(
            models.ToList()/*List*/,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    public async virtual Task Delete(BaseRequestConfig<TEntity> requestConfig, bool CascadeDelete = false, CancellationToken cancellationToken = default)
    {
        var toDelete = GetAll(requestConfig);

        if (!await toDelete.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        if (CascadeDelete)
        {
            await HandleChildrenDeletion(await toDelete.ToListAsync(cancellationToken), CascadeDelete, cancellationToken).ConfigureAwait(false);
        }

        await toDelete.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
    }

    protected async virtual Task HandleChildrenDeletion(IEnumerable<TEntity> DeletedParents, bool HandleChildren, CancellationToken cancellationToken)
    {
        Dictionary<Type, IList> typeChildrenDictionary = new();

        var populateChildrenToDeleteMethod =
            GetType()
            .GetMethod(
                nameof(PopulateChildrenListFromModel),
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        var childListPopulaters =
            _childActs
            .Select(_ =>
            {
                var childType = _.Key;
                typeChildrenDictionary.Add(childType, Activator.CreateInstance(typeof(List<>).MakeGenericType(childType)) as IList);

                return (Action<TEntity>)(async model =>
                await ((Task)populateChildrenToDeleteMethod
                .MakeGenericMethod(childType)
                .Invoke(this, new object[] { typeChildrenDictionary[childType], model, null, _.Value, cancellationToken })).ConfigureAwait(false));
            })
            .Aggregate((Action<TEntity>)(_ => { }), (act1, act2) => act1 + act2);

        foreach (var item in DeletedParents)
        {
            childListPopulaters(item);
        }

        await DeleteChildren(typeChildrenDictionary.Where(_ => _.Value.Count > 0), HandleChildren, cancellationToken).ConfigureAwait(false);
    }

    protected async Task DeleteChildren(IEnumerable<KeyValuePair<Type, IList>> typeChildrenListPairs, bool HandleChildren, CancellationToken cancellationToken)
    {
        if (!typeChildrenListPairs.Any())
        {
            return;
        }

        var DeleteChildrenMethod =
            GetType().GetMethod(
                nameof(CallChildrenActDelete),
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        foreach (var childTypeList in typeChildrenListPairs)
        {
            await ((Task)DeleteChildrenMethod
                .MakeGenericMethod(childTypeList.Key)
                .Invoke(this, new object[] { childTypeList.Value, HandleChildren, _childActs[childTypeList.Key].genericActs, cancellationToken }))
                .ConfigureAwait(false);
        }
    }

    protected async Task CallChildrenActDelete<Child>(List<Child> toDeleteChildren, bool HandleChildren, IEntityRepository<Child> childActs, CancellationToken cancellationToken)
        where Child : class,IHaveOne<TEntity>
    {
        if (toDeleteChildren.Count > 0)
        {
            await childActs.Delete(toDeleteChildren, HandleChildren, cancellationToken).ConfigureAwait(false);
        }
    }
}