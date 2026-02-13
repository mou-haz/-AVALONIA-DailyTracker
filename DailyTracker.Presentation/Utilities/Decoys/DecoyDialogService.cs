using Avalonia.Controls.ApplicationLifetimes;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;
using DailyTracker.Base.Domain.Helpers.ResultRecords;
using DailyTracker.MVVM.Finances.ViewModels.Flyout;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class DecoyDialogService : IDialogService
{
    private Func<TopLevel> _topLevelFactory = () => Avalonia.Application.Current.ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow!,
        ISingleViewApplicationLifetime singleViewPlatform => TopLevel.GetTopLevel(singleViewPlatform.MainView),
        _ => null
    };

    public void Initialize(object senderFunc)
    {
    }

    public ValueTask<Result<bool>> ShowMessageAsync(IDialogMessage message) => ValueTask.FromResult(Result<bool>.Ok(default));

    public ValueTask<Result<string>> PromptTextAsync(TextInputDialogMessage message) =>
        ValueTask.FromResult(Result<string>.Ok(default));

    public ValueTask<Result<double>> PromptNumberAsync(NumericInputDialogMessage message) =>
        ValueTask.FromResult(Result<double>.Ok(default));

    public ValueTask<Result<double>> SendDialogForInput(WalletProfitDialogMessage message)
    {
        throw new NotImplementedException();
    }

    public ValueTask<Result<DateTime?>> PromptDateTimeAsync(DatetimeInputDialogMessage message) =>
        ValueTask.FromResult(Result<DateTime?>.Ok(DateTime.Now));

    public ValueTask<Result<T>> PromptChoiceAsync<T>(ClosedEnumerationInputDialogMessage<T> message) =>
        ValueTask.FromResult(Result<T>.Ok(default));

    public ValueTask<Result<T>> PromptAsync<T>(InputDialogMessage<T> message) =>
        ValueTask.FromResult(Result<T>.Ok(default));

    public ValueTask<Result<T>> SendDialogWithReturn<T>(InputDialogMessage<T> message) =>
        ValueTask.FromResult(Result<T>.Ok(default));
}