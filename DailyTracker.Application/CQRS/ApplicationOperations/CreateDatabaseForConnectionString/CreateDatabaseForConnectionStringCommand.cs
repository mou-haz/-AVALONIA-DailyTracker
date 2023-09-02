namespace DailyTracker.Application.ApplicationOperations;
internal sealed record CreateDatabaseForConnectionStringCommand(DataProviderType ProviderType,string ConnectionString,bool SyncCurrentDbToNewSource) : QueryBase<Result<bool>>;
