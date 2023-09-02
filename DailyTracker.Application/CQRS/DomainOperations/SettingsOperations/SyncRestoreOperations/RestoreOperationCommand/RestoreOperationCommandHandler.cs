using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;
using DailyTracker.Base.Domain.UnitOfWorks;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;

namespace DailyTracker.Application.DomainOperations;

internal sealed class RestoreOperationCommandHandler : SyncRestoreQueryHandler, IQueryHandler<RestoreOperationCommand,Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDataStorageFactory _dataStorageFactory;

    public RestoreOperationCommandHandler(IFileFolderPickerService filePickerService, IDialogService dialogService, IUnitOfWork unitOfWork, IDataStorageFactory dataStorageFactory)
        : base(filePickerService, dialogService)
    {
        _unitOfWork = unitOfWork;
        _dataStorageFactory = dataStorageFactory;
    }

    public async Task<Result> Handle(RestoreOperationCommand request, CancellationToken cancellationToken)
    {
        SyncDelegate _restoreDelegate = async (providerType, sourceConnectionString) =>
        {
            using var sourceDataStorage = _dataStorageFactory.GetDataStorage(providerType,sourceConnectionString);

            if(!await sourceDataStorage.VerifyDb(cancellationToken).ConfigureAwait(false))
            {
                return Result.Error("failed to verify Db, please provide compatable db");
            }

            await _unitOfWork.OverrideFromContextAsync(sourceDataStorage,false, cancellationToken).ConfigureAwait(false);
            return Result.Ok("عملية ناجحة");
        };

        return await CommonSyncPathway(_restoreDelegate, SyncMode.FullSync, cancellationToken)
            .ConfigureAwait(false);
    }
}