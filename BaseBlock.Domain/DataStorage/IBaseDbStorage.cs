namespace DailyTracker.Base.Domain.UnitOfWorks.DataStorage;

public interface IBaseDbStorage
{
    /// <summary>
    /// Saves the data, that was added through the repositories.
    /// </summary>
    /// <param name="cancellationToken">A CancellationToken to observe while waiting for the task to complete.</param>
    /// <returns>A task that represents the asynchronous save operation.
    /// The task result contains the number of state entries written to the underlying data storage.</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<bool> VerifyDb(CancellationToken cancellationToken = default);

    bool CanConnect();
    Task<bool> CanConnectAsync(CancellationToken cancellationToken);

    Task ResetAsync(CancellationToken cancellationToken);
}