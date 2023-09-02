using System.Diagnostics;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Persistance.Configurations;

namespace DailyTracker.Persistance.DbSource;

public class LoggingDbContext : BaseDbContext, ILogStorage
{
    public DbSet<ApplogEntity> ApplogSet { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite(connectionString: $"{"LoggingDb.db".GetFullPath().GetAsSqliteConnectionString()}")
            .ReplaceService<IMigrationsSqlGenerator, CustomMigrationGenerator>()
            .UseProjectables(options => options.CompatibilityMode(EntityFrameworkCore.Projectables.Infrastructure.CompatibilityMode.Full))
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .EnableSensitiveDataLogging()
            .EnableDetailedErrors()
            .LogTo(_ => Debug.WriteLine($"LoggingDbContext Info :: \r\n {_}"), Microsoft.Extensions.Logging.LogLevel.Information);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(BaseEntityConfiguration<>).Assembly,
            _ => _ == typeof(ApplogEntityConfiguration));
    }
}