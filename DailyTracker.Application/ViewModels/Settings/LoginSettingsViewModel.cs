using CommunityToolkit.Mvvm.Messaging.Messages;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class LoginSettingsViewModel : ViewModelBase, ISupportMessageUnitCommunication<SettingsViewModel>
{
    private readonly ILocalSettingsService SettingsService;
    
    public LoginSettingsViewModel(ILocalSettingsService settingsService, ICommonServices commonServices)
        : base(commonServices)
    {
        SettingsService = settingsService;
        IncludeOldPasswordSupport = SettingsService.Initiated;

        Load();
    }

    public bool IncludeOldPasswordSupport { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdatePasswordCommand))]
    private string oldPassword = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdatePasswordCommand))]
    [NotifyPropertyChangedFor(nameof(UnMatch))]
    private string newPassword = "";

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(UpdatePasswordCommand))]
    [NotifyPropertyChangedFor(nameof(UnMatch))]
    private string newPasswordRepeat = "";
    public bool UnMatch => NewPassword != NewPasswordRepeat;

    [ObservableProperty]
    private bool oldPasswordCorrect = false;

    public bool UseWindowsHelloForLogin
    {
        get => SettingsService.UseWindowsHelloForLogin;
        set
        {
            //TODO: AuthenticationService
            //if (value)
            //{
            //    KeyCredentialManager.RequestCreateAsync(Environment.UserName, KeyCredentialCreationOption.ReplaceExisting).GetResults();
            //}
            //else
            //{
            //    KeyCredentialManager.DeleteAsync(Environment.UserName).GetResults();
            //}

            SetProperty(SettingsService.UseWindowsHelloForLogin, value, SettingsService, (o, v) => o.UseWindowsHelloForLogin = v,nameof(UseWindowsHelloForLogin));
        }
    }

    public string WindowsHelloPublicKeyHint
    {
        get => SettingsService.WindowsHelloPublicKeyHint;
        set => SetProperty(SettingsService.WindowsHelloPublicKeyHint, value, SettingsService, (o, v) => o.WindowsHelloPublicKeyHint = v);
    }

    int ISupportMessageUnitCommunication<SettingsViewModel>._commonMessageChannelId { get; set; }

    [RelayCommand(IncludeCancelCommand = true)]
    private async Task OnUpdatePassword(CancellationToken cancellationToken)
    {
        var _hashedOldMainPassword = await _mediator.Send(
            new GetEntityAsQuery<SettingsEntity, byte[]>(
                new SelectorRequestConfig<SettingsEntity, byte[]>(
                    Select: _ => _.HashedMainpassword,
                    Where: _ => _.SerialNumber == SettingsService.SerialNumber)),
            cancellationToken).ConfigureAwait(false);

        if (IncludeOldPasswordSupport && !CheckOldPassword(_hashedOldMainPassword))
        {
            return;
        }

        await DecorateTask(
            _mediator.Send(new UpdateUserPassword(NewPassword, SettingsService.SerialNumber), cancellationToken),
            "تحديث كلمة المرور",
            UpdatePasswordCancelCommand).ConfigureAwait(false);

        Messenger.Send(new PropertyChangedMessage<bool>(this, nameof(WelcomeViewModel.IsCurrentPageValid), false, true), ((ISupportMessageUnitCommunication<SettingsViewModel>)this)._commonMessageChannelId);

        bool CheckOldPassword(byte[] _hashedOldMainPassword) => HelperMethods.ValidateRfcDerivedEncrypt(OldPassword, _hashedOldMainPassword)
                        && NewPassword != OldPassword
                        && NewPassword == NewPasswordRepeat;
    }
}