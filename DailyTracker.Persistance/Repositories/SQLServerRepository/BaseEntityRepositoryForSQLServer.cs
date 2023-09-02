namespace DailyTracker.Persistance.Repositories;

public partial class BaseEntityRepositoryForSQLServer<TEntity> : BaseEntityRepository<TEntity> where TEntity : class, IBaseEntity
{
    public BaseEntityRepositoryForSQLServer(DbContext _dbSource)
        : base(_dbSource) { }

    public override BulkConfig GetInsertConfig() =>
        new()
        {
            IncludeGraph = true,
        };

    protected async override Task InsertChildObjects(IEnumerable<TEntity> InsertedParents, CancellationToken cancellationToken)
    {
        await Task.CompletedTask.ConfigureAwait(false);
    }

    public override BulkConfig GetUpdateConfig() =>
        new()
        {
            IncludeGraph = true,
        };

    public async override Task SyncWithModels(IEnumerable<TEntity> toPersistEntities, Expression<Func<TEntity, bool>> currentEntitiesFilter = null, SyncMode syncMode = SyncMode.Upsert, CancellationToken cancellationToken = default)
    {
        IList<TEntity> toSync = toPersistEntities.ToList();

        var bulkConfig = new BulkConfig()
        {
            IncludeGraph = true,
        };
        bulkConfig.SetSynchronizeFilter(currentEntitiesFilter);

        if (syncMode == SyncMode.FullSync)
        {
            await DbSource
                .BulkInsertOrUpdateOrDeleteAsync(
                entities: toSync,
                bulkConfig: bulkConfig,
                cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
        else if (syncMode == SyncMode.Upsert)
        {
            await DbSource
                .BulkInsertOrUpdateAsync(
                entities: toSync,
                bulkConfig: bulkConfig,
                cancellationToken: cancellationToken)
                .ConfigureAwait(false);
        }
    }
}