using Avalonia.Platform.Storage;
using DailyTracker.Application.Services.FilePicker;

namespace DailyTracker.Infrastructure.Services.FilePickerService;

public sealed class FileFolderPickerService(IStartupControl startupControl) : IFileFolderPickerService
{
    public async ValueTask<PickerResult> PickFileAsync(string buttonText = "Select", bool ThumbanailView = false,
        IList<string>? filterTypes = null)
    {
        var topLevel = await GetTopLevel().ConfigureAwait(false);
        var storageProvider = topLevel.StorageProvider;

        if (topLevel is null || !storageProvider.CanOpen)
        {
            throw new Exception("[FileFolderPickerService] Unsupported platform");
        }

        FilePickerOpenOptions filePickerOptions = new()
        {
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("File Filter")
                {
                    Patterns = filterTypes.Select(type => $"*{type}").ToArray().AsReadOnly()
                }
            ],
        };

        var resultList = await storageProvider.OpenFilePickerAsync(filePickerOptions).ConfigureAwait(false);
        var result = resultList[0];

        return result == null
            ? throw new OperationCanceledException()
            : new PickerResult(result.Name, result.Name, result.Name.Split(".").Last(), result.Path.LocalPath, result);
    }

    private async Task<TopLevel?> GetTopLevel() => TopLevel.GetTopLevel(await startupControl.GetMainNavigationFrame().ConfigureAwait(false) as Control);

    public async ValueTask<PickerResult> PickFolderAsync(string buttonText = "Select", bool ThumbanailView = false,
        IList<string> filterTypes = null)
    {
        var topLevel = await GetTopLevel().ConfigureAwait(false);
        var storageProvider = topLevel?.StorageProvider;

        if (topLevel is null || !storageProvider.CanOpen)
        {
            throw new Exception("[FileFolderPickerService] Unsupported platform");
        }

        FolderPickerOpenOptions filePickerOptions = new()
        {
            AllowMultiple = false,
        };

        var resultList = await storageProvider.OpenFolderPickerAsync(filePickerOptions).ConfigureAwait(false);
        var result = resultList[0];

        return result == null
            ? throw new OperationCanceledException()
            : new PickerResult(result.Name, result.Name, result.Name.Split(".").Last(), result.Path.AbsolutePath,
                result);
    }
}