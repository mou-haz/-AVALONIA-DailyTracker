using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Persistance.DataSource;

namespace DailyTracker.Persistance.DbSource;

public sealed class MySQLDb : PersistanceDbContext
{
    private readonly string _connectionString = null;

    public MySQLDb(string connectionString)
    {
        if (!connectionString?.Contains("AllowLoadLocalInfile=true") ?? false)
        {
            connectionString += ";AllowLoadLocalInfile=true;";
        }
        _connectionString = connectionString;
    }

    public MySQLDb()
    {
        _connectionString = "Server=localhost; User ID=newuser; Password=00000000; Database=debugDailyTrackerDb";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseMySql(_connectionString,ServerVersion.AutoDetect(_connectionString));

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<NotificationEntity>().Property(_ => _.Repeat).HasColumnName("RepeatProperty");
        modelBuilder.ConfigureMySQLCustomDbMethods();
    }

    public async override Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = true, CancellationToken cancellationToken = default)
    {
        if (dataStorage is not PersistanceDbContext sourceDbContext)
        {
            return;
        }
        //delete children bfr parents;
        await CheckpointSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await TodosSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await FinanceSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await WalletSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await ShortcutAccessSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await ShortcutSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await ProcessSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await NotePointSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await NotesSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await NotificationSet.IgnoreAutoIncludes().ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.TodosSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
        
        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.CheckpointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.WalletSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.FinanceSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.ProcessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.ShortcutSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.ShortcutAccessSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.NotesSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.NotePointSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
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

        await SettingsSet.ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);

        await this.BulkInsertOrUpdateAsync(
            await sourceDbContext.SettingsSet.ToListAsync(cancellationToken).ConfigureAwait(false),
            new BulkConfig(),
            null,
            cancellationToken: cancellationToken).ConfigureAwait(false);
    }
}
