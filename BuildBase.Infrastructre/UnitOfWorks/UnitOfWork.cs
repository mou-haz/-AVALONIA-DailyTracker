using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Base.Infrastructure.UnitOfWorks.DomainEventsDispatching;

namespace DailyTracker.Base.Infrastructure.UnitOfWorks;

public partial class UnitOfWork : IUnitOfWork
{
    private readonly IDataStorage _dataStorageDispatcher;
    private readonly IDomainEventsDispatcher _domainEventsDispatcher;

    public UnitOfWork(IDataStorage dataStorageDispatcher, IDomainEventsDispatcher domainEventsDispatcher)
    {
        _dataStorageDispatcher = dataStorageDispatcher;
        _domainEventsDispatcher = domainEventsDispatcher;
    }

    public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
    {
        await _domainEventsDispatcher.DispatchEventsAsync(cancellationToken);

        return await _dataStorageDispatcher.SaveChangesAsync(cancellationToken);
    }

    public async Task OverrideFromContextAsync(IDataStorage dataStorage, bool GetUserSettingsFromNewSource = false, CancellationToken cancellationToken = default)
    {
        await _dataStorageDispatcher.OverrideFromContextAsync(dataStorage,GetUserSettingsFromNewSource, cancellationToken: cancellationToken);
    }

    public async Task SyncWithContextAsync(IDataStorage dataStorage, CancellationToken cancellationToken)
    {
        await _dataStorageDispatcher.SyncWithContextAsync(dataStorage, cancellationToken);
    }
}