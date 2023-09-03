//using System.Data.SQLite;
using System.IO;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Persistance.DataSource;
using SQLite;

namespace DailyTracker.Persistance.DbSource;

public sealed class SQLiteDb : PersistanceDbContext
{
    private readonly string _connectionString = null;

    public SQLiteDb()
    {
        _connectionString = @"E:\[OWN]Projects\WINUI3.DailyTracker\testDb.db".GetAsSqliteConnectionString();
    }

    public SQLiteDb(string connectionString)
    {
        //_connectionString = @"E:\[OWN]Projects\WINUI3.DailyTracker\testDb.db".GetAsSqliteConnectionString();
        _connectionString = connectionString;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite(_connectionString)
            .ReplaceService<IMigrationsSqlGenerator, CustomMigrationGenerator>();

        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ConfigureSqliteCustomDbMethods();
    }

    public async override Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = true, CancellationToken cancellationToken = default)
    {
        if (dataStorage is not PersistanceDbContext dbContext)
        {
            return;
        }

        await ExecuteOverrideFromContext(dbContext, GetUserSettingsFromNewSource, cancellationToken).ConfigureAwait(false);

        await Database.CloseConnectionAsync().ConfigureAwait(false);
    }

    private async Task ExecuteOverrideFromContext(PersistanceDbContext dbContext, bool GetUserSettingsFromNewSource, CancellationToken cancellationToken)
    {
        if (!dbContext.Database.IsSqlite())
        {
            await OverrideFromContextBase(dbContext, GetUserSettingsFromNewSource, cancellationToken).ConfigureAwait(false);
            return;
        }

        var settingsItem = await SettingsSet.FirstOrDefaultAsync(cancellationToken).ConfigureAwait(false);

        var _sourceDbPath = Extensions.GetDbPathForSQLiteConnectionString(dbContext.Database.GetDbConnection().ConnectionString);
        var _currentDbPath = Extensions.GetDbPathForSQLiteConnectionString(_connectionString);

        if (Path.GetFullPath(_sourceDbPath) == Path.GetFullPath(_currentDbPath))
        {
            return;
        }

        var sourceConnection = new SQLiteAsyncConnection(_sourceDbPath, false);
       
        await sourceConnection.BackupAsync(_currentDbPath).ConfigureAwait(false);
        await sourceConnection.CloseAsync().ConfigureAwait(false);

        if (GetUserSettingsFromNewSource)
        {
            return;
        }

        await SettingsSet.ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false);
        await SettingsSet.AddAsync(settingsItem, cancellationToken).ConfigureAwait(false);
        await SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}