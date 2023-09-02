namespace DailyTracker.Base.Domain.UnitOfWorks.DataStorage;

public interface IDataStorage : IBaseDbStorage, IDisposable
{
    Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = false, CancellationToken cancellationToken = default);
    Task SyncWithContextAsync(IDataStorage dataStorage, CancellationToken cancellationToken);
}
