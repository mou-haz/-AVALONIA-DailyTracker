using DailyTracker.Application.Services;

namespace DailyTracker.Application.ApplicationOperations;

public abstract class SyncRestoreQueryHandler
{
    protected delegate Task<Result> SyncDelegate(DataProviderType ProviderType, string sourceConnectionString);

    protected readonly IFileFolderPickerService _filePickerService;
    protected readonly IDialogService _dialogService;

    public SyncRestoreQueryHandler(IFileFolderPickerService filePickerService, IDialogService dialogService)
    {
        _filePickerService = filePickerService;
        _dialogService = dialogService;
    }

    protected async Task<Result> CommonSyncPathway(SyncDelegate syncFunction, SyncMode syncMode, CancellationToken cancellationToken)
    {
        var _dataProviderType = await _dialogService.InputClosedMultipleChoiceDialogAsync(
            ResourcesLocalizationService.LoadLocalizedResource("SelectDatabaseProviderType"),
            "",
            typeof(DataProviderType).GetEnumValues().Cast<DataProviderType>(),
            "",
            DataProviderType.SQLite, 
            ResourcesLocalizationService.LoadLocalizedResource("ConfirmPosResponse"),
            ResourcesLocalizationService.LoadLocalizedResource("ConfirmNegResponse"))
            .ConfigureAwait(false);
        
        if (!_dataProviderType.IsOk)
        {
            return Result.Error("Couldn't obtain database provider type");
        }

        var tempDbPath = Path.GetTempFileName();
        var _connectionString = _dataProviderType.Value switch
        {
            DataProviderType.SQLServer or DataProviderType.MySQL => await GetSqlServerConnectionString().ConfigureAwait(false),

            DataProviderType.SQLite => await GetSqliteDbPathAndCopyToTempPath(tempDbPath).ConfigureAwait(false),

            _ => throw new NotImplementedException(),
        };

        var syncResult = await syncFunction(
            _dataProviderType.Value,
            _connectionString.Value).ConfigureAwait(false);

        return await FinalizeRestoreOperation(tempDbPath, syncMode, syncResult).ConfigureAwait(false);
    }

    private async Task<Result<string>> GetSqlServerConnectionString()
    {
        return await _dialogService.InputStringDialogAsync(
            "type connection string for Sql Server",
            "ConnectionString",
            "",
            "موافق",
            "إلغاء").ConfigureAwait(false);
    }

    private async Task<Result<string>> GetSqliteDbPathAndCopyToTempPath(string tempDbPath)
    {
        var dbFile = await _filePickerService.PickFileAsync(
                     buttonText: "البحث عن ملفات لقاعدة البيانات",
                     ThumbanailView: false,
                     filterTypes: new List<string>() { ".db" })
            .ConfigureAwait(false);

        if (dbFile == null)
        {
            return Result<string>.Error("failed to get valid Db file");
        }

        File.Copy(dbFile.Path, tempDbPath, true);

        return Result<string>.Ok(tempDbPath.GetAsSqliteConnectionString(pooling: false));
    }

    private async Task<Result> FinalizeRestoreOperation(string tempDbPath, SyncMode syncMode, Result syncResult)
    {
        File.Delete(tempDbPath);

        if (!syncResult.IsOk)
        {
            return syncResult;
        }

        await _dialogService.ShowAsync("مزامنة قاعدة البيانات",
            "تم مزامنة قاعدة البيانات بنجاح. سيتم أعادة تشغيل البرنامج")
            .ConfigureAwait(false);

        //TODO: implement restart Service
        //var result = await CoreApplication.RequestRestartAsync(null);

        //// Restart request denied, send a toast to tell the user to restart manually.
        //if (result == AppRestartFailureReason.NotInForeground || result == AppRestartFailureReason.Other)
        //{
            await _dialogService.ShowAsync("مزامنة قاعدة البيانات", "تم رفض إعادة تشغيل البرنامج. سيتم الخروج من البرنامج الان")
                .ConfigureAwait(false);

            Environment.Exit(0);
        //}

        return syncResult;
    }
}