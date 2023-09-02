namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepository<TEntity>
{
    public async virtual Task SyncWithModels(IEnumerable<TEntity> toPersistEntities, Expression<Func<TEntity, bool>> currentEntitiesFilter = null, SyncMode syncMode = SyncMode.Upsert, CancellationToken cancellationToken = default)
    {
        if (typeof(TEntity).IsDerivedFromType<IBaseAuditableEntity>())
        {
            await SyncWithEditableModels(toPersistEntities, currentEntitiesFilter, syncMode, cancellationToken)
                .ConfigureAwait(false);
            
            return;
        }

        var fullSync = syncMode == SyncMode.FullSync;

        var currentIds =
            await GetAs(new SelectorRequestConfig<TEntity,long>(
                Select: _ => _.Id,
                Where: currentEntitiesFilter))
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (fullSync)
        {
            await DeleteNonExistingInSyncModels(toPersistEntities.Select(_ => _.Id), currentIds, cancellationToken).ConfigureAwait(false);
        }

        var toUpsertChildren = toPersistEntities.GroupBy(_ => currentIds.Contains(_.Id)).ToDictionary(x => x.Key, x => x.AsList());

        if (toUpsertChildren.TryGetValue(false, out var toInsert))
        {
            await Insert(toInsert, cancellationToken).ConfigureAwait(false);
        }

        if (toUpsertChildren.TryGetValue(true, out var toUpdate))
        {
            await Update(toUpdate, cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
    }

    protected async virtual Task SyncWithEditableModels(IEnumerable<TEntity> toPersistEntities, Expression<Func<TEntity, bool>> currentEntitiesFilter = null, SyncMode syncMode = SyncMode.Upsert, CancellationToken cancellationToken = default)
    {
        var fullSync = syncMode == SyncMode.FullSync;

        var currentIdLastupdatePairs =
            await GetAs(new SelectorRequestConfig<TEntity, KeyValuePair<long, DateTime>>(
                Select: _ => new KeyValuePair<long, DateTime>(_.Id, (_ as BaseAuditableEntity).LastModified),
                Where: currentEntitiesFilter))
            .ToDictionaryAsync(
                _ => _.Key,
                _ => _.Value,
                cancellationToken)
            .ConfigureAwait(false);

        var currentIds = currentIdLastupdatePairs.Select(_ => _.Key).ToList();

        if (fullSync)
        {
            await DeleteNonExistingInSyncModels(toPersistEntities.Select(_ => _.Id), currentIds, cancellationToken).ConfigureAwait(false);
        }

        var toUpsertChildren = toPersistEntities.GroupBy(_ => currentIds.Contains(_.Id)).ToDictionary(x => x.Key, x => x.AsList());

        if (toUpsertChildren.TryGetValue(false, out var toInsert))
        {
            await Insert(toInsert, cancellationToken).ConfigureAwait(false);
        }

        if (toUpsertChildren.TryGetValue(true, out var toUpdate))
        {
            await Update(toUpdate.Where(_ => fullSync || (_ as BaseAuditableEntity).LastModified > currentIdLastupdatePairs[_.Id]), cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
    }

    private async Task HandleNonAutoGeneratingPrimaryColumn(List<TEntity> toSyncModels, bool fullSync, CancellationToken cancellationToken)
    {
        Action<BulkConfig> bulkAction =
            fullSync
            ? null
            : (_ => _.OnConflictUpdateWhereSql = (existing, inserted) => $"{inserted}.{nameof(BaseAuditableEntity.LastModified)} > {existing}.{nameof(BaseAuditableEntity.LastModified)}");

        await DbSource.BulkInsertOrUpdateAsync(
            toSyncModels,
            bulkAction: bulkAction,
            cancellationToken: cancellationToken);

        if (fullSync)
        {
            await DeleteNonExistingInSyncModels(
                toSyncModels.Select(_ => _.Id),
                GetAs(new SelectorRequestConfig<TEntity, long>(
                    Select: _ => _.Id),
                    true)
                .AsEnumerable(),
                cancellationToken)
                .ConfigureAwait(false);
        }
    }

    protected async Task DeleteNonExistingInSyncModels(IEnumerable<long> toSyncModelsIds,IEnumerable<long> currentEntitiesIds,CancellationToken cancellationToken)
    {
        await Delete(
                new BaseRequestConfig<TEntity>()
                {
                    Where = _ => currentEntitiesIds
                    .Except(toSyncModelsIds)
                    .Contains(_.Id),
                },
                true,
                cancellationToken)
            .ConfigureAwait(false);
    }
}