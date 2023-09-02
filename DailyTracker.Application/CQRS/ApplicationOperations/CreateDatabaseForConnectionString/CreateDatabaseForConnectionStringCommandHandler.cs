using DailyTracker.Base.Domain.UnitOfWorks.DataStorage;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;

namespace DailyTracker.Application.ApplicationOperations;
internal sealed class CreateDatabaseForConnectionStringCommandHandler : IQueryHandler<CreateDatabaseForConnectionStringCommand, Result<bool>>
{
    private readonly IDataStorageFactory dataStorageFactory;
    private readonly IDataStorage currentDataStorage;

    public CreateDatabaseForConnectionStringCommandHandler(IDataStorageFactory _dataStorageFactory, IDataStorage _dataStorage)
    {
        dataStorageFactory = _dataStorageFactory;
        currentDataStorage = _dataStorage;
    }

    public async Task<Result<bool>> Handle(CreateDatabaseForConnectionStringCommand request, CancellationToken cancellationToken)
    {
        var _dataStorage = dataStorageFactory.GetDataStorage(request.ProviderType, request.ConnectionString);
        
        if (!await _dataStorage.VerifyDb(cancellationToken).ConfigureAwait(false))
        {
            return Result<bool>.Error("Couldn't apply migration to new db");
        }

        if (request.SyncCurrentDbToNewSource)
        {
            await _dataStorage.OverrideFromContextAsync(currentDataStorage, true, cancellationToken: cancellationToken).ConfigureAwait(false);
        }

        return Result<bool>.Ok(true);
    }
}