using System;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Labs.Controls;
using Avalonia.Threading;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;
using DailyTracker.Base.Domain.Helpers.ResultRecords;
using DailyTracker.Controls;
using DailyTracker.TestDesktop;

namespace DailyTracker.Application.Services;

public sealed class DialogService : IDialogService
{
    private Func<TopLevel> _topLevelFactory;

    public void Initialize(object senderFunc)
    {
        _topLevelFactory = App.GetTopLevel;
    }

    public async ValueTask<Result<bool>> ShowMessageAsync(DialogMessage message)
    {
        var result = await CommonShowAsync(message, _message => _message.Content).ConfigureAwait(false);
        return result.Item1 == ContentDialogResult.Primary;
    }

    public ValueTask<Result<T>> PromptAsync<T>(InputDialogMessage<T> message)
    {
        throw new NotImplementedException();
    }

    public async ValueTask<Result<string>> PromptTextAsync(TextInputDialogMessage message)
    {
        var result = await CommonShowAsync(message, _message => new TextBox
        {
            AcceptsReturn = false,
            Height = 32,
            Watermark = _message.PlaceholderText,
            Text = _message.DefaultValue,
            SelectionStart = _message.DefaultValue.Length
        }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<string>.Ok(await Dispatcher.UIThread.InvokeAsync(() =>result.Item2.Text))
            : Result<string>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<double>> PromptNumberAsync(NumericInputDialogMessage message)
    {
        return default;
        /*var result = await CommonShowAsync(message, _message => new NumberBox
        {
            Height = 32,
            PlaceholderText = _message.PlaceholderText,
            Value = _message.DefaultValue,
            Minimum = _message.Minimum,
            Maximum = _message.Maximum,
            SmallChange = _message.SmallChange,
            LargeChange = _message.LargeChange,
            SimpleNumberFormat = _message.DecimalPlaces == 0 ? "#" : "#." + Enumerable.Repeat("#", _message.DecimalPlaces),
        }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<double>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Value))
            : Result<double>.Error("Error : operation cancelled by user");*/
    }

    public async ValueTask<Result<DateTime?>> PromptDateTimeAsync(DatetimeInputDialogMessage message)
    {
        var result = await CommonShowAsync(message, _message =>
            new DateTimePicker
            {
                Height = 32,
                AllowNullInput = _message.AllowNullInput,
                SelectedValue = _message.DefaultValue,
                EmptyPlaceholder = _message.PlaceholderText,
                Header = _message.PlaceholderText,
                DisplayFormat = _message.DisplayFormat
            }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<DateTime?>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.SelectedValue))
            : Result<DateTime?>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<T>> PromptChoiceAsync<T>(ClosedEnumerationInputDialogMessage<T> message)
    {
        var result = await CommonShowAsync(message, _message =>
            new ComboBox
            {
                Height = 45,
                PlaceholderText = _message.PlaceholderText,
                //Header = _message.PlaceholderText,
                ItemsSource = _message.ItemSource,
                SelectedItem = _message.DefaultValue,
                DisplayMemberBinding = new Binding(_message.DisplayMemberPath, BindingMode.OneWay)
            }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<T>.Ok(await Dispatcher.UIThread.InvokeAsync(() => (T)result.Item2.SelectedItem))
            : Result<T>.Error("Error : operation cancelled by user");
    }

    private Task<(ContentDialogResult, TContent)> CommonShowAsync<T, TContent>(T message,
        Func<T, TContent> contentCreator) where T : DialogMessage
    {
        //Func<object> contentCreator
        //so content is created on UI Thread
        try
        {
            var topRoot = _topLevelFactory();
            if (topRoot is null)
            {
                return Task.FromException<(ContentDialogResult, TContent)>(new Exception("[DialogService] Can't get topLevel"));
            }

            return Dispatcher.UIThread.InvokeAsync(() => CommonDialogTaskImpl(message, topRoot));
        }
        catch (Exception ex)
        {
            return Task.FromException<(ContentDialogResult, TContent)>(ex);
        }

        async Task<(ContentDialogResult, TContent)> CommonDialogTaskImpl(T _message, TopLevel topLevel)
        {
            var content = contentCreator(_message);
            var dialog = new ContentDialog
            {
                Title = _message.Title,
                Content = content,
                PrimaryButtonText = _message.OkButtonText,
                PrimaryButtonCommand = _message.OkButtonCommand,
                SecondaryButtonText = _message.CancelButtonText,
                SecondaryButtonCommand = _message.CancelButtonCommand,
            };

            return (await dialog.ShowAsync(topLevel as Window), content);
        }
    }
}