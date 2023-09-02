using DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;

namespace DailyTracker.Application.ApplicationOperations;
internal sealed class ValidateSQLConnectionCommandHandler : IQueryHandler<ValidateSQLConnectionCommand, Result<bool>>
{
    private readonly IDataStorageFactory dataStorageFactory;

    public ValidateSQLConnectionCommandHandler(IDataStorageFactory dataStorageFactory)
    {
        this.dataStorageFactory = dataStorageFactory;
    }

    public async Task<Result<bool>> Handle(ValidateSQLConnectionCommand request, CancellationToken cancellationToken)
    {
        var _dataStorage = dataStorageFactory.GetDataStorage(request.DataProviderType, request.ConnectionString);

        return Result<bool>.Ok(await _dataStorage.CanConnectAsync(cancellationToken)
            .ConfigureAwait(false));
    }
}