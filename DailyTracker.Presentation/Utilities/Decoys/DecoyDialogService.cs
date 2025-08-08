using Avalonia.Controls.ApplicationLifetimes;
using DailyTracker.Base.Application.Services.DialogService.DialogMessages;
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

    public void Initialize(object senderFunc)
    {
    }

    public ValueTask<Result<bool>> ShowAsync(DialogMessage message) => ValueTask.FromResult(Result<bool>.Ok(default));

    public ValueTask<Result<string>> GetTextDialogAsync(TextInputDialogMessage message) =>
        ValueTask.FromResult(Result<string>.Ok(default));

    public ValueTask<Result<double>> InputDigitDialogAsync(NumericInputDialogMessage message) =>
        ValueTask.FromResult(Result<double>.Ok(default));

    public ValueTask<Result<double>> GetWalletProfitDialogAsync(WalletProfitDialogMessage message)
    {
        throw new NotImplementedException();
    }

    public ValueTask<Result<DateTime?>> InputDateTimeDialogAsync(DatetimeInputDialogMessage message) =>
        ValueTask.FromResult(Result<DateTime?>.Ok(DateTime.Now));

    public ValueTask<Result<T>>
        InputClosedMultipleChoiceDialogAsync<T>(ClosedEnumerationInputDialogMessage<T> message) =>
        ValueTask.FromResult(Result<T>.Ok(default));

    public ValueTask<Result<T>> SendDialogWithReturn<T>(InputDialogMessage<T> message) =>
        ValueTask.FromResult(Result<T>.Ok(default));
}