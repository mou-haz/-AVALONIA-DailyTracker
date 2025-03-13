using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Platform.Storage;
using DailyTracker.Application.Common.Services.FilePickerService;
using DailyTracker.TestDesktop;

namespace DailyTracker.Infrastructure.Services.FilePickerService;

public sealed class FileFolderPickerService() : IFileFolderPickerService
{
    public async ValueTask<PickerResult> PickFileAsync(string buttonText = "Select", bool ThumbanailView = false,
        IList<string>? filterTypes = null)
    {
        var topLevel = App.GetTopLevel();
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

    public async ValueTask<PickerResult> PickFolderAsync(string buttonText = "Select", bool ThumbanailView = false,
        IList<string> filterTypes = null)
    {
        var topLevel = App.GetTopLevel();
        var storageProvider = topLevel.StorageProvider;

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