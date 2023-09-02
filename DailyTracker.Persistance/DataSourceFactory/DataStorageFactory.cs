using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;

namespace DailyTracker.Persistance.DataSourceFactory;

public class DataStorageFactory : IDataStorageFactory
{

    public IDataStorage GetDataStorage(DataProviderType providerType, string connectionString)
    {
        return providerType switch
        {
            DataProviderType.SQLServer => new SQLServerDb(connectionString),
            DataProviderType.MySQL => new MySQLDb(connectionString),
            DataProviderType.SQLite => new SQLiteDb(connectionString),
            _ => throw new NotImplementedException(),
        };
    }
}
