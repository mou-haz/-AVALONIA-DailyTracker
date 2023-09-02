using System.Diagnostics;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;

namespace DailyTracker.Persistance.DbSource;

public abstract class BaseDbContext : DbContext, IBaseDbStorage
{
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder.ConfigureArdalisSmartEnums();

        configurationBuilder
            .Properties<DateTime>()
            .HaveConversion<DateTimeConverter>();

        configurationBuilder
            .Properties<DateTime?>()
            .HaveConversion<NullableDateTimeConverter>();

        configurationBuilder
           .Properties<bool>()
           .HaveConversion<int>();

        configurationBuilder.DefaultTypeMapping<bool>(_ => _.HasConversion<int>());

        configurationBuilder.DefaultTypeMapping<DateTime>(_ => _.HasConversion<DateTimeConverter>());
    }

    public async Task ResetAsync(CancellationToken cancellationToken)
    {
        await Database.EnsureDeletedAsync(cancellationToken).ConfigureAwait(false);
        await Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
    }

    public bool CanConnect() => Database.CanConnect();
    public async Task<bool> CanConnectAsync(CancellationToken cancellationToken) => await Database.CanConnectAsync(cancellationToken).ConfigureAwait(false);

    public async Task<bool> VerifyDb(CancellationToken cancellationToken = default)
    {
        try
        {
            await Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Db Migrations Error :: {ex.GetExceptionDescription()}");
            return false;
        }
    }
}