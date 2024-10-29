using Avalonia.Controls.ApplicationLifetimes;
using DailyTracker.Base.Domain.Helpers.ResultRecords;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class DecoyDialogService : IDialogService
{
    private Func<TopLevel> _topLevelFactory = () => Avalonia.Application.Current.ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow!,
        ISingleViewApplicationLifetime singleViewPlatform => TopLevel.GetTopLevel(singleViewPlatform.MainView),
        _ => null
    };

    public void Initialize(object senderFunc){}
    
    public ValueTask<Result<bool>> ShowAsync(string title, Exception ex, string ok = "Ok", string cancel = null,
        object sender = null)
    {
        return ShowAsync(title, ex.Message, ok, cancel, sender);
    }

    public ValueTask<Result<bool>> ShowAsync(Result result, string ok = "Ok", string cancel = null,
        object sender = null)
    {
        return ShowAsync("Title", result.Message, ok, cancel, sender);
    }

    public async ValueTask<Result<bool>> ShowAsync(string title, string content, string ok = "Ok", string cancel = null,
        object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(Result<bool>.Ok(false)), sender)
            .ConfigureAwait(false);
    }

    public async ValueTask<Result<bool>> ShowAsync(string title, string content, string ok = "Ok",
        ICommand okCommand = null, string cancel = null, ICommand cancelCommand = null, object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(Result<bool>.Ok(false)), sender)
            .ConfigureAwait(false);
    }

    private async ValueTask<Result<T>> CommonShowAsync<T>(Func<ValueTask<Result<T>>> _dialogValueTask, object sender)
    {
        try
        {
            return await Dispatcher.UIThread.InvokeAsync(() => _dialogValueTask().AsTask()).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            return Result<T>.Error(ex.GetExceptionDescription());
        }
    }

    public async ValueTask<Result<string>> InputStringDialogAsync(string title, string placeholderText,
        string defaultText, string okButtonText, string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(Result<string>.Ok(string.Empty)), sender)
            .ConfigureAwait(false);
    }

    public async ValueTask<Result<double>> InputDigitDialogAsync(string title, string placeholderText,
        double defaultValue, string okButtonText, string cancelButtonText, int decimalPlaces = 0, double minimum = 0,
        double maximum = double.MaxValue, double smallChange = 1, double largeChange = 1, object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(Result<double>.Ok(1)), sender)
            .ConfigureAwait(false);
    }

    public async ValueTask<Result<DateTime>> InputDateTimeDialogAsync(string title, string placeholderText,
        DateTime defaultDatetime, string okButtonText, string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(Result<DateTime>.Ok(DateTime.Now)), sender)
            .ConfigureAwait(false);
    }

    public async ValueTask<Result<T>> InputClosedMultipleChoiceDialogAsync<T>(string title, string placeholderText,
        IEnumerable<T> itemSource, string DisplayMemberName, T defaultItem, string okButtonText,
        string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(() => ValueTask.FromResult(default(Result<T>)), sender)
            .ConfigureAwait(false);
    }
}