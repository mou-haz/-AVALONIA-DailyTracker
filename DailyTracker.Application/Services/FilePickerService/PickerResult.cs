namespace DailyTracker.Application.Services;

public sealed record PickerResult(
    string Name,
    string DisplayName,
    string ContentType,
    string Path,
    object PickerItem)
{
    //TODO: Extension Methods to get PickerResult from picker Directly
    //public static PickerResult FromStorageFile(File result)
    //{
    //    return new PickerResult(result.Name, result.DisplayName, result.ContentType, result.Path, result);
    //}

    //public static PickerResult FromStorageFolder(Folder result)
    //{
    //    return new PickerResult(result.Name, result.DisplayName, result.DisplayType, result.Path, result);
    //}
}
