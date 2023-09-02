namespace DailyTracker.Application.Services;

public interface IFileFolderPickerService
{
    Task<PickerResult> PickFileAsync(string buttonText = "Select", bool ThumbanailView = false, IList<string> filterTypes = null);
    Task<PickerResult> PickFolderAsync(string buttonText = "Select", bool ThumbanailView = false, IList<string> filterTypes = null);

}