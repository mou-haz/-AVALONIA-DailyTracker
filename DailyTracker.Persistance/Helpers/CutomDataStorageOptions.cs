namespace DailyTracker.Persistance.DbSource;

public sealed record CutomDataStorageOptions(
    DataProviderType DataProviderType,
    string ConnectionString);
