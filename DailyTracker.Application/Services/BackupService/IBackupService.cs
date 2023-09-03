namespace DailyTracker.Application.Services;

public interface IBackupService
{
    Task<Result> BackUp(CancellationToken cancellationToken = default);
    Task ExecuteBackup(string path);
    Task<Result<string>> GetBackupSavePath(CancellationToken cancellationToken);
}