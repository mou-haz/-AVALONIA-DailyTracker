using System.Diagnostics;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Persistance.Configurations;
using DailyTracker.Persistance.Repositories;

namespace DailyTracker.Persistance.DbSource;

public abstract class PersistanceDbContext : BaseDbContext, IDataStorage
{
    public DbSet<TodoEntity> TodosSet { get; set; }
    public DbSet<CheckpointEntity> CheckpointSet { get; set; }
    public DbSet<WalletEntity> WalletSet { get; set; }
    public DbSet<FinanceEntity> FinanceSet { get; set; }
    public DbSet<NoteEntity> NotesSet { get; set; }
    public DbSet<NotepointEntity> NotePointSet { get; set; }
    public DbSet<ProcessEntity> ProcessSet { get; set; }
    public DbSet<ShortcutEntity> ShortcutSet { get; set; }
    public DbSet<ShortcutAccessEntity> ShortcutAccessSet { get; set; }
    public DbSet<SettingsEntity> SettingsSet { get; set; }
    public DbSet<ApplogEntity> ApplogSet { get; set; }
    public DbSet<NotificationEntity> NotificationSet { get; set; }

    public abstract Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = true, CancellationToken cancellationToken = default);

    public async virtual Task SyncWithContextAsync(IDataStorage dataStorage, CancellationToken cancellationToken)
    {
        if (dataStorage is not PersistanceDbContext sourceDbContext)
        {
            return;
        }

        var repositoryFactory = new RepositoryFactory(this);

        await repositoryFactory.GetGenericRepository<TodoEntity>().SyncWithModels(
            await sourceDbContext.TodosSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<CheckpointEntity>().SyncWithModels(
            await sourceDbContext.CheckpointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<WalletEntity>().SyncWithModels(
            await sourceDbContext.WalletSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<FinanceEntity>().SyncWithModels(
            await sourceDbContext.FinanceSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<ProcessEntity>().SyncWithModels(
            await sourceDbContext.ProcessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<ShortcutEntity>().SyncWithModels(
            await sourceDbContext.ShortcutSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<ShortcutAccessEntity>().SyncWithModels(
            await sourceDbContext.ShortcutAccessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<NoteEntity>().SyncWithModels(
            await sourceDbContext.NotesSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<NotepointEntity>().SyncWithModels(
            await sourceDbContext.NotePointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await repositoryFactory.GetGenericRepository<NotificationEntity>().SyncWithModels(await sourceDbContext.NotificationSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            null,
            SyncMode.Upsert,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseProjectables(options => options.CompatibilityMode(EntityFrameworkCore.Projectables.Infrastructure.CompatibilityMode.Full))
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            //.UseLazyLoadingProxies(true, true)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .LogTo(_ => Debug.WriteLine("DbContext Info :: \r\n" + _), Microsoft.Extensions.Logging.LogLevel.Error);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BaseEntityConfiguration<>).Assembly);
    }

    public async Task OverrideFromContextBase(PersistanceDbContext sourceDbContext, bool GetUserSettingsFromNewSource = true, CancellationToken cancellationToken = default)
    {
        var settingsItem = await SettingsSet.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);

        if (!await Database.EnsureDeletedAsync(cancellationToken).ConfigureAwait(false) 
            || !await VerifyDb(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await SyncWithContextAsync(sourceDbContext, cancellationToken).ConfigureAwait(false);

        if (settingsItem is null)
        {
            return;
        }

        if (!GetUserSettingsFromNewSource)
        {
            SettingsSet.Add(settingsItem);
            await SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            ChangeTracker.Clear();
        }
        else
        {
            await this.BulkInsertAsync(
                await sourceDbContext.SettingsSet.ToListAsync(cancellationToken).ConfigureAwait(false),
                new BulkConfig(),
                null,
                cancellationToken: cancellationToken).ConfigureAwait(false);
        }
    }
}