using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;
using DailyTracker.Base.Domain.UnitOfWorks;
using DailyTracker.Base.Domain.UnitOfWorks.DataStorageFactory;

namespace DailyTracker.Application.DomainOperations;

internal sealed class SyncOperationCommandHandler : SyncRestoreQueryHandler, IQueryHandler<SyncOperationCommand,Result>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IDataStorageFactory _dataStorageFactory;

    public SyncOperationCommandHandler(IFileFolderPickerService filePickerService, IDialogService dialogService, IUnitOfWork unitOfWork, IDataStorageFactory dataStorageFactory)
        : base(filePickerService, dialogService)
    {
        _unitOfWork = unitOfWork;
        _dataStorageFactory = dataStorageFactory;
    }

    public async Task<Result> Handle(SyncOperationCommand request, CancellationToken cancellationToken)
    {
        SyncDelegate _syncDelegate = async (providerType, sourceConnectionString) =>
        {
            using var sourceDataStorage = _dataStorageFactory.GetDataStorage(providerType, sourceConnectionString);

            if (!await sourceDataStorage.VerifyDb(cancellationToken).ConfigureAwait(false))
            {
                return Result.Error("failed to verify Db, please provide compatable db");
            }

            await _unitOfWork.SyncWithContextAsync(sourceDataStorage, cancellationToken).ConfigureAwait(false);
            return Result.Ok("عملية ناجحة");
        };
        
        return await CommonSyncPathway(_syncDelegate, SyncMode.FullSync, cancellationToken)
            .ConfigureAwait(false);
    }
}