using System.Text;
using Avalonia.Data;
using Avalonia.Threading;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Base.Domain.Helpers.ResultRecords;
using FluentAvalonia.UI.Controls;

namespace DailyTracker.Application.Services;

public sealed class DialogService : IDialogService
{
    private Func<TopLevel> _topLevelFactory;

    public void Initialize(object senderFunc)
    {
        _topLevelFactory = App.GetTopLevel;
    }

    public ValueTask<Result<bool>> ShowAsync(string title, Exception ex, string ok = "Ok", string cancel = null, object sender = null)
    {
        return ShowAsync(title, ex.Message, ok, cancel, sender);
    }

    public ValueTask<Result<bool>> ShowAsync(Result result, string ok = "Ok", string cancel = null, object sender = null)
    {
        return ShowAsync("Title", result.Message, ok, cancel, sender);
    }

    public async ValueTask<Result<bool>> ShowAsync(string title, string content, string ok = "Ok", string cancel = null, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
            .ConfigureAwait(false);

        async ValueTask<Result<bool>> DialogValueTask()
        {
            var dialog = new ContentDialog()
            {
                Title = title,
                Content = content,
                PrimaryButtonText = ok,
            };

            if (cancel != null)
            {
                dialog.CloseButtonText = cancel;
            }

            var _result = await dialog.ShowAsync(_topLevelFactory());
            return Result<bool>.Ok(_result == ContentDialogResult.Primary);
        }
    }

    public async ValueTask<Result<bool>> ShowAsync(string title, string content, string ok = "Ok", ICommand okCommand = null, string cancel = null, ICommand cancelCommand = null, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
            .ConfigureAwait(false);

        async ValueTask<Result<bool>> DialogValueTask()
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = content,
                PrimaryButtonText = ok,
                PrimaryButtonCommand = okCommand
            };

            if (cancel != null)
            {
                dialog.CloseButtonText = cancel;
                dialog.CloseButtonCommand = cancelCommand;
            }

            var _result = await dialog.ShowAsync(_topLevelFactory());
            return Result<bool>.Ok(_result == ContentDialogResult.Primary);
        }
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

    public async ValueTask<Result<string>> InputStringDialogAsync(string title, string placeholderText, string defaultText, string okButtonText, string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
           .ConfigureAwait(false);

        async ValueTask<Result<string>> DialogValueTask()
        {
            var inputTextBox = new TextBox
            {
                AcceptsReturn = false,
                Height = 32,
                Watermark = placeholderText,
                Text = defaultText,
                SelectionStart = defaultText.Length
            };

            var dialog = new ContentDialog
            {
                Content = inputTextBox,
                Title = title,
                IsSecondaryButtonEnabled = true,
                PrimaryButtonText = okButtonText,
                SecondaryButtonText = cancelButtonText,
            };

            return await dialog.ShowAsync(_topLevelFactory()) == ContentDialogResult.Primary
                ? Result<string>.Ok(inputTextBox.Text)
                : Result<string>.Error("Error : operation cancelled by user");
        };
    }

    public async ValueTask<Result<double>> InputDigitDialogAsync(string title, string placeholderText, double defaultValue, string okButtonText, string cancelButtonText, int decimalPlaces = 0, double minimum = 0, double maximum = double.MaxValue, double smallChange = 1, double largeChange = 1, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
           .ConfigureAwait(false);

        async ValueTask<Result<double>> DialogValueTask()
        {
            var inputNumberbox = new NumberBox
            {
                Height = 32,
                PlaceholderText = placeholderText,
                Value = defaultValue,
                Minimum = minimum,
                Maximum = maximum,
                SmallChange = smallChange,
                LargeChange = largeChange,
                NumberFormatter = _ =>
                {
                    var formatBuilder = new StringBuilder();
                    formatBuilder.Append("{0:0.");

                    for (var counter = 0; counter < decimalPlaces; counter++)
                    {
                        formatBuilder.Append('#');
                    }

                    formatBuilder.Append('}');

                    return string.Format(formatBuilder.ToString(), _);
                },
            };

            var dialog = new ContentDialog
            {
                Content = inputNumberbox,
                Title = title,
                IsSecondaryButtonEnabled = true,
                PrimaryButtonText = okButtonText,
                SecondaryButtonText = cancelButtonText
            };

            return await dialog.ShowAsync(_topLevelFactory()) == ContentDialogResult.Primary
                ? Result<double>.Ok(inputNumberbox.Value)
                : Result<double>.Error("Error : operation cancelled by user");
        }
    }

    public async ValueTask<Result<DateTime>> InputDateTimeDialogAsync(string title, string placeholderText, DateTime defaultDatetime, string okButtonText, string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
           .ConfigureAwait(false);

        async ValueTask<Result<DateTime>> DialogValueTask()
        {
            var intputDatetimeBox = new DatePicker()
            {
                Height = 32,
                //AllowNullInput = false,
                //NullText = placeholderText,
                //EditValue = defaultDatetime,
                //TextInputSettings = new TextInputMaskSettings()
                //{
                //    Mask = "MM/dd/yyyy hh:mm tt",
                //    MaskType = MaskType.DateTimeAdvancingCaret
                //},
                //ShowDefaultButtons = true,
                //ShowClearButton = false
                //Header = placeholderText
            };

            var dialog = new ContentDialog
            {
                Content = intputDatetimeBox,
                Title = title,
                IsSecondaryButtonEnabled = true,
                PrimaryButtonText = okButtonText,
                SecondaryButtonText = cancelButtonText,
            };

            return await dialog.ShowAsync(_topLevelFactory()) == ContentDialogResult.Primary
                ? Result<DateTime>.Ok(intputDatetimeBox.SelectedDate?.Date ?? DateTime.Now)
                : Result<DateTime>.Error("Error : operation cancelled by user");
        }
    }

    public async ValueTask<Result<T>> InputClosedMultipleChoiceDialogAsync<T>(string title, string placeholderText, IEnumerable<T> itemSource, string DisplayMemberName, T defaultItem, string okButtonText, string cancelButtonText, object sender = null)
    {
        return await CommonShowAsync(DialogValueTask, sender)
           .ConfigureAwait(false);

        async ValueTask<Result<T>> DialogValueTask()
        {
            var inputCombobox = new ComboBox
            {
                Height = 45,
                PlaceholderText = placeholderText,
                //Header = placeholderText,
                ItemsSource = itemSource,
                SelectedItem = defaultItem,
                DisplayMemberBinding = new Binding(DisplayMemberName,BindingMode.OneWay)
            };

            var dialog = new ContentDialog
            {
                Content = inputCombobox,
                Title = title,
                IsSecondaryButtonEnabled = true,
                PrimaryButtonText = okButtonText,
                SecondaryButtonText = cancelButtonText
            };

            return await dialog.ShowAsync(_topLevelFactory()) == ContentDialogResult.Primary
                ? Result<T>.Ok((T)inputCombobox.SelectedItem)
                : Result<T>.Error("Error : operation cancelled by user");
        }
    }
}