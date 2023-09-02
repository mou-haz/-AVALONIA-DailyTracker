using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class PersonalInformationSettingsViewModel : ObservableRecipient, ISupportMessageUnitCommunication<SettingsViewModel>
{
    private readonly IMediator _mediator;
    private readonly IDialogService _dialogService;

    public PersonalInformationSettingsViewModel(IDialogService dialogService, IMediator mediator)
    {
        Settings = new SettingsModel();
        Settings.SetValidationEditing();

        Settings.PropertyChanged += (sender, arg) => SavePersonalInformationCommand.NotifyCanExecuteChanged();

        _dialogService = dialogService;
        _mediator = mediator;
    }

    [ObservableProperty]
    private SettingsModel _settings;

    int ISupportMessageUnitCommunication<SettingsViewModel>._commonMessageChannelId { get; set; }

    [RelayCommand]
    private async Task OnShowErrors()
    {
        await _dialogService.ShowAsync(Resources.ValidateInput, Settings.AllErrors)
            .ConfigureAwait(false);
    }

    [RelayCommand(CanExecute = nameof(CanSavePersonalInformation))]
    private async Task OnSavePersonalInformation(CancellationToken cancellationToken)
    {
        await _mediator.Send(new DeleteEntitiesByRequestCommand<SettingsEntity>(new BaseRequestConfig<SettingsEntity>(), false), cancellationToken)
            .ConfigureAwait(false);

        var _toInsertSettingsEntity = Settings.GetBaseEntity();
        _toInsertSettingsEntity.HashedMainpassword = HelperMethods.RfcDerivedEncrypt("0000");
        await _mediator.Send(new InsertEntityCommand<SettingsEntity>(_toInsertSettingsEntity), cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(
            new UpdateSettingsCommand(
                new Tuple<string, object>(nameof(ILocalSettingsService.SerialNumber), Settings.SerialNumber)),
            cancellationToken).ConfigureAwait(false);

        Messenger.Send(new PropertyChangedMessage<bool>(this, nameof(WelcomeViewModel.IsCurrentPageValid), false, true), ((ISupportMessageUnitCommunication<SettingsViewModel>)this)._commonMessageChannelId);
    }

    private bool CanSavePersonalInformation()
    {
        Settings.Validate();
        return !Settings.HasErrors;
    }
}