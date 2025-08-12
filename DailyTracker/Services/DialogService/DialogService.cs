using Avalonia.Data;
using Avalonia.Threading;
using DailyTracker.Application.Shortcut.ExtractShortcuts;
using DailyTracker.Application.Wallets.UpdateWalletProfit;
using DailyTracker.Base.Application.Services.BackupRestore;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Base.Domain.Helpers.ResultRecords;
using DailyTracker.Controls;
using DailyTracker.MVVM.Finances.Messages;
using DailyTracker.MVVM.Finances.ViewModels.Flyout;
using DailyTracker.MVVM.Settings.ViewModels.Backup;
using DailyTracker.MVVM.TitleBar.QuickReminders;
using DailyTracker.MVVM.Wallet.Models;
using DailyTracker.SharedUI.Strings;
using FluentAvalonia.UI.Controls;

namespace DailyTracker.Application.Services;

public sealed class DialogService : IDialogService
{
    private Func<TopLevel> _topLevelFactory;

    public void Initialize(object senderFunc)
    {
        _topLevelFactory = senderFunc as Func<TopLevel> ?? App.GetTopLevel;
    }

    public async ValueTask<Result<bool>> ShowMessageAsync(DialogMessage message)
    {
        var result = await CommonShowAsync(message, _message => _message.Content).ConfigureAwait(false);
        return result.Item1 is ContentDialogResult.Primary;
    }

    public async ValueTask<Result<string>> PromptTextAsync(TextInputDialogMessage message)
    {
        var result = await CommonShowAsync(message, _message => new TextBox
        {
            AcceptsReturn = false,
            Watermark = _message.PlaceholderText,
            Text = _message.DefaultValue,
            SelectionStart = _message.DefaultValue.Length
        }).ConfigureAwait(false);

        return result.Item1 is ContentDialogResult.Primary
            ? Result<string>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Text))
            : Result<string>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<double>> PromptNumberAsync(NumericInputDialogMessage message)
    {
        var result = await CommonShowAsync(message, _message => new NumberBox
        {
            PlaceholderText = _message.PlaceholderText,
            Value = _message.DefaultValue,
            Minimum = _message.Minimum,
            Maximum = _message.Maximum,
            SmallChange = _message.SmallChange,
            LargeChange = _message.LargeChange,
            SimpleNumberFormat =
                _message.DecimalPlaces == 0 ? "#" : "#." + Enumerable.Repeat("#", _message.DecimalPlaces),
        }).ConfigureAwait(false);

        return result.Item1 is ContentDialogResult.Primary
            ? Result<double>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Value))
            : Result<double>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<DateTime?>> PromptDateTimeAsync(DatetimeInputDialogMessage message)
    {
        var result = await CommonShowAsync(message, _message =>
            new DateTimePicker
            {
                AllowNullInput = _message.AllowNullInput,
                SelectedValue = _message.DefaultValue,
                EmptyPlaceholder = _message.PlaceholderText,
                Header = _message.PlaceholderText,
                DisplayFormat = _message.DisplayFormat
            }).ConfigureAwait(false);

        return result.Item1 is ContentDialogResult.Primary
            ? Result<DateTime?>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.SelectedValue))
            : Result<DateTime?>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<T>> PromptChoiceAsync<T>(ClosedEnumerationInputDialogMessage<T> message)
    {
        var result = await CommonShowAsync(message, _message =>
            new ComboBox
            {
                PlaceholderText = _message.PlaceholderText,
                //Header = _message.PlaceholderText,
                ItemsSource = _message.ItemSource,
                SelectedItem = _message.DefaultValue,
                DisplayMemberBinding = new Binding(_message.DisplayMemberPath, BindingMode.OneWay)
            }).ConfigureAwait(false);

        return result.Item1 is ContentDialogResult.Primary
            ? Result<T>.Ok(await Dispatcher.UIThread.InvokeAsync(() => (T)result.Item2.SelectedItem))
            : Result<T>.Error("Error : operation cancelled by user");
    }

    public async ValueTask<Result<T>> PromptAsync<T>(InputDialogMessage<T> message)
    {
        object? result = message switch
        {
            BackupRestoreHandlerMessage actualMessage => await HandleBackupRestoreHandlerMessage(actualMessage)
                .ConfigureAwait(false),
            WalletProfitDialogMessage walletProfitMessage => await HandleWalletProfitDialogMessage(walletProfitMessage)
                .ConfigureAwait(false),
            QuickReminderMessage reminderMessage => await HandleQuickReminderMessage(reminderMessage)
                .ConfigureAwait(false),
            FinanceMarkingMessage financeMarkingMessage => await HandleFinanceMarkingMessage(financeMarkingMessage)
                .ConfigureAwait(false),
            ExtractShortcutsMessage extractShortcutsMessage => await Handle(extractShortcutsMessage)
                .ConfigureAwait(false),
            _ => throw new NotImplementedException("[DialogService] Unknown Prompt")
        };
        
        return result?.TryGetAsType<Result<T>>(out var castedResult) is true ? castedResult! : default;
    }

    private async ValueTask<Result<FinanceMarking>> HandleFinanceMarkingMessage(
        FinanceMarkingMessage actualMessage)
    {
        var result = await CommonShowAsync(actualMessage, message => new FinanceMarkingDialog()
        {
            Data = message.DefaultValue
        }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<FinanceMarking>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Data))
            : Result<FinanceMarking>.Error("Error : operation cancelled by user");
    }

    private async ValueTask<Result<QuickReminderData>> HandleQuickReminderMessage(
        QuickReminderMessage actualMessage)
    {
        var result = await CommonShowAsync(actualMessage, message => new QuickReminderDialog()
        {
            Data = message.DefaultValue
        }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<QuickReminderData>.Ok(await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Data))
            : Result<QuickReminderData>.Error("Error : operation cancelled by user");
    }

    private async ValueTask<Result<IBackupRestoreHandler>> HandleBackupRestoreHandlerMessage(
        BackupRestoreHandlerMessage actualMessage)
    {
        var result = await CommonShowAsync(actualMessage, message =>
            new BackupRestoreOptionsDialog(message.Options)).ConfigureAwait(false);

        return result.Item1 is ContentDialogResult.Primary
            ? Result<IBackupRestoreHandler>.Ok(await Dispatcher.UIThread.InvokeAsync(result.Item2.GetDialogResult))
            : Result<IBackupRestoreHandler>.Error("Error : operation cancelled by user");
    }

    private async ValueTask<Result<WalletProfitUpdateData>> HandleWalletProfitDialogMessage(
        WalletProfitDialogMessage actualMessage)
    {
        var result = await CommonShowAsync(actualMessage, message => new WalletProfitPopup
        {
            DataContext = (WalletModel?)message.Context
        }).ConfigureAwait(false);

        return result.Item1 == ContentDialogResult.Primary
            ? Result<WalletProfitUpdateData>.Ok(await Dispatcher.UIThread.InvokeAsync(result.Item2.GetProfitUpdateData))
            : Result<WalletProfitUpdateData>.Error("Error : operation cancelled by user");
    }

    private async ValueTask<Result<ExtractShortcutsRequestDetails>> Handle(
        ExtractShortcutsMessage actualMessage)
    {
        var result = await CommonShowAsync(actualMessage, message => new ExtractShortcutsOptionsDialog()
        {
            Data = message.DefaultValue
        }).ConfigureAwait(false);

        if (result.Item1 != ContentDialogResult.Primary)
        {
            return Result<ExtractShortcutsRequestDetails>.Error("Error : operation cancelled by user");
        }

        var response = await Dispatcher.UIThread.InvokeAsync(() => result.Item2.Data);

        if (string.IsNullOrWhiteSpace(response.ToExtractPath) || response.Depth <= 0)
        {
            return Result<ExtractShortcutsRequestDetails>.Error(Resources.IncorrectFilling);
        }

        return Result<ExtractShortcutsRequestDetails>.Ok(response);
    }

    private Task<(ContentDialogResult, TContent)> CommonShowAsync<T, TContent>(T message,
        Func<T, TContent> contentCreator) where T : DialogMessage
    {
        //Func<object> contentCreator
        //so content is created on UI Thread
        try
        {
            var topRoot = _topLevelFactory();
            return topRoot is null
                ? Task.FromException<(ContentDialogResult, TContent)>(
                    new Exception("[DialogService] Can't get topLevel"))
                : Dispatcher.UIThread.InvokeAsync(() => CommonDialogTaskImpl(message, topRoot));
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

            return (await dialog.ShowAsync(topLevel), content);
        }
    }
}