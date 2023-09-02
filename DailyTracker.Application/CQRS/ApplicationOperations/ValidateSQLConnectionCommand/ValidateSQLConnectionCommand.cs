namespace DailyTracker.Application.ApplicationOperations;
internal sealed record ValidateSQLConnectionCommand(DataProviderType DataProviderType,string ConnectionString) : QueryBase<Result<bool>>;
