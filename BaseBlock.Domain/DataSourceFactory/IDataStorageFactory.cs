using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;

namespace DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;
public interface IDataStorageFactory
{
    IDataStorage GetDataStorage(DataProviderType providerType,string connectionString);
}
