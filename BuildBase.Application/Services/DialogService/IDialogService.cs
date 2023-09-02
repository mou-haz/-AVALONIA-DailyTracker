using System.Windows.Input;

namespace DailyTracker.Base.Application.Services;

public interface IDialogService
{
    void Initialize(object senderFactory);
    Task<Result<double>> InputDigitDialogAsync(string title, string placeholderText, double defaultValue, string okButtonText, string cancelButtonText, int decimalPlaces = 0, double minimum = 0, double maximum = double.MaxValue, double smallChange = 1, double largeChange = 1, object sender = null);
    Task<Result<string>> InputStringDialogAsync(string title, string placeholderText, string defaultText, string okButtonText, string cancelButtonText, object sender = null);
    Task<Result<DateTime>> InputDateTimeDialogAsync(string title, string placeholderText, DateTime defaultDatetime, string okButtonText, string cancelButtonText, object sender = null);
    Task ShowAsync(Result result, string ok = "Ok", string cancel = null, object sender = null);
    Task ShowAsync(string title, Exception ex, string ok = "Ok", string cancel = null, object sender = null);
    Task<Result<bool>> ShowAsync(string title, string content, string ok = "Ok", string cancel = null, object sender = null);
    Task<Result<bool>> ShowAsync(string title, string content, string ok, ICommand okCommand, string cancel = null, ICommand cancelCommand = null, object sender = null);
    Task<Result<T>> InputClosedMultipleChoiceDialogAsync<T>(string title, string placeholderText, IEnumerable<T> itemSource, string DisplayMemberName, T defaultItem, string okButtonText, string cancelButtonText, object sender = null);
}