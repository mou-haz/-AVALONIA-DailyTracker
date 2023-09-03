namespace DailyTracker.Application.Services;

public sealed partial class BackupService : IBackupService
{
    public string compressor_7z = @"C:\Program Files\7-Zip\7z.exe";

    private readonly IMediator _mediator;
    private readonly IDialogService _dialogService;
    private readonly IFileFolderPickerService _filePickerService;

    public BackupService(IMediator mediator, IDialogService dialogService, IFileFolderPickerService fileFolderPickerService)
    {
        _mediator = mediator;
        _dialogService = dialogService;
        _filePickerService = fileFolderPickerService;
    }

    public async Task ExecuteBackup(string path)
    {
        await _mediator.Send(new ExecuteBackupOperationCommand(path));
    }

    //TODO: Scheduled backup and colud save 
    public async Task<Result> BackUp(CancellationToken cancellationToken = default)
    {
        var compressRequest = await _dialogService.ShowAsync("إخطار", "هل تريد إنشاء نسخة مضغوطة لقاعدة البيانات", "موافق", "إلغاء");
        if (!compressRequest.IsOk)
        {
            return Result<string>.Error(compressRequest.Message, compressRequest.Description);
        }

        var result = compressRequest.Value
            ? await CompressingBackup(cancellationToken).ConfigureAwait(false)
            : await CommonBackup(cancellationToken).ConfigureAwait(false);

        if (!result.IsOk)
        {
            return result;
        }

        return Result.Ok($"تم النسخ الاحتياطي بنجاح. اسم الملف:" + Environment.NewLine + $"{result.Value.BackupName}");
    }

    private async Task<Result<BackupFileResultDetails>> CompressingBackup(CancellationToken cancellationToken)
    {
        try
        {
            var compressPassword = await GetCompressPassword(cancellationToken).ConfigureAwait(false);
            if (!compressPassword.IsOk)
            {
                return Result<BackupFileResultDetails>.Error(compressPassword.Message, compressPassword.Description);
            }

            var _backupResult = await CommonBackup(cancellationToken).ConfigureAwait(false);
            if (!_backupResult.IsOk)
            {
                return _backupResult;
            }

            var CompressResult = Compress(_backupResult.Value.BackupName, compressPassword.Value);
            if (!CompressResult.IsOk)
            {
                return Result<BackupFileResultDetails>.Error(CompressResult.Message, CompressResult.Description);
            }

            //var message = $"تم النسخ الاحتياطي للملف: {_backupResult.Value.BackupName}.zip بواسطة: {AppSettingsBase.Current.UserName} بكلمة مرور: {compressPassword.Value}";
            var message = $"تم النسخ الاحتياطي للملف: {_backupResult.Value.BackupName}.zip بكلمة مرور: {compressPassword.Value}";

            return Result<BackupFileResultDetails>.Ok(new BackupFileResultDetails(_backupResult.Value.SavePath, _backupResult.Value.BackupName, message));
        }
        catch (Exception ex)
        {
            return Result<BackupFileResultDetails>.Error("Backuping operation failed", ex.GetExceptionDescription());
        }
    }

    private async Task<Result<BackupFileResultDetails>> CommonBackup(CancellationToken cancellationToken)
    {
        try
        {
            var PathResult = await GetBackupSavePath(cancellationToken).ConfigureAwait(false);
            if (!PathResult.IsOk)
            {
                return Result<BackupFileResultDetails>.Error(PathResult.Message, PathResult.Description);
            }

            var backup_name = $@"{PathResult.Value}\backup-{DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss")}.db";
            //var add_info = $"تم النسخ الاحتياطي للملف: {backup_name} بواسطة: {AppSettingsBase.Current.UserName}";
            var add_info = $"تم النسخ الاحتياطي للملف: {backup_name}";

            await ExecuteBackup(backup_name).ConfigureAwait(false);

            return Result<BackupFileResultDetails>.Ok(new BackupFileResultDetails(PathResult.Value, backup_name, add_info));
        }
        catch (Exception ex)
        {
            return Result<BackupFileResultDetails>.Error("Backuping operation failed", ex.GetExceptionDescription());
        }
    }

    private async Task<Result<string>> GetCompressPassword(CancellationToken cancellationToken)
    {
        try
        {
            var tempPassRequest = await _dialogService.InputStringDialogAsync(
                "كلمة مرور الملف المضغوط",
                "أدخل كلمة المرور لضغط الملف (حروف إنجليزية أو أرقام فقط)",
                "", "موافق", "إلغاء");

            if (!tempPassRequest.IsOk)
            {
                return Result<string>.Error(tempPassRequest.Message, tempPassRequest.Description);
            }

            return Result<string>.Ok(tempPassRequest.Value);
        }
        catch (Exception ex)
        {
            return Result<string>.Error("failed to get compress password", $"{ex.Message} \r\n {ex.ToString()}");
        }
    }

    private Result Compress(string backup_name, string compress_password = null)
    {
        try
        {
            using (var _zip = new Ionic.Zip.ZipFile())
            {
                if (compress_password != null)
                {
                    _zip.Password = compress_password;
                }

                _zip.AddFile(backup_name, "");
                _zip.CompressionLevel = Ionic.Zlib.CompressionLevel.BestCompression;

                _zip.Save($@"{backup_name}.zip");
            }

            return Result.Ok();
        }
        catch (Exception ex)
        {
            return Result.Error("Compression Failed", ex.GetExceptionDescription());
        }
    }

    public async Task<Result<string>> GetBackupSavePath(CancellationToken cancellationToken)
    { 
        try
        {
            var folderResult = await _filePickerService.PickFolderAsync(
                    buttonText: "اختيار مكان حفظ النسخة الاحتياطية لقاعدة البيانات",
                    ThumbanailView: false);

            if (folderResult != null)
            {
                return Result<string>.Ok(folderResult.Path);
            }

            var _confirmationRequest = await _dialogService.ShowAsync("خطأ", "برجاء اختيار مسار صحيح.");
            if (!_confirmationRequest.IsOk)
            {
                return Result<string>.Error(_confirmationRequest.Message, _confirmationRequest.Description);
            }

            if (!_confirmationRequest.Value)
            {
                return Result<string>.Error("تم الإلغاء بواسطة المستخدم");
            }

            return await GetBackupSavePath(cancellationToken);
        }
        catch (Exception ex)
        {
            return Result<string>.Error("Failed to get Save path", ex.GetExceptionDescription());
        }
    }
}