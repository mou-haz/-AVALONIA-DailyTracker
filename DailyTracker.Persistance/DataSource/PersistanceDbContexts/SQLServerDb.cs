using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Persistance.DataSource;

namespace DailyTracker.Persistance.DbSource;

public sealed class SQLServerDb : PersistanceDbContext
{
    private readonly string _connectionString = null;

    public SQLServerDb(string connectionString)
    {
        _connectionString = connectionString;
    }

    public SQLServerDb()
    {
        _connectionString = @"Server=tcp:testserver149.database.windows.net,1433;Initial Catalog=testdatabase;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;Authentication=""Active Directory Default"";";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(_connectionString);

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureSQLServerCustomDbMethods();
    }

    public async override Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = true, CancellationToken cancellationToken = default)
    {
        if (dataStorage is not PersistanceDbContext sourceDbContext)
        {
            return;
        }
        
        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.TodosSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        
        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.CheckpointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.WalletSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.FinanceSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.ProcessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.ShortcutSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.ShortcutAccessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.NotesSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.NotePointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.NotificationSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        if (!GetUserSettingsFromNewSource)
        {
            return;
        }

        if (!await sourceDbContext.SettingsSet.AnyAsync(cancellationToken).ConfigureAwait(false))
        {
            return;
        }

        await this.BulkInsertOrUpdateOrDeleteAsync(
            await sourceDbContext.SettingsSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
