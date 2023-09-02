namespace DailyTracker.Application.Services;

public sealed class LoginService : ILoginService
{
    private readonly IMediator _mediator;
    private readonly IMessenger _messenger;
    private readonly IDialogService _dialogService;
    private readonly ILocalSettingsService _settingService;

    //TODO: implement an ui-agnostic login service, what are the possiblities ?!
    public LoginService(IMediator mediator, IMessenger messageService, IDialogService dialogService, ILocalSettingsService settingService)
    {
        IsAuthenticated = false;
        _messenger = messageService;
        _dialogService = dialogService;
        _mediator = mediator;
        _settingService = settingService;
    }

    public bool IsAuthenticated { get; set; } = true;

    public async Task<bool> IsWindowsHelloEnabledAsync()
    {
        return false;
        //return await KeyCredentialManager.IsSupportedAsync();
    }

    public bool IsWindowsHelloEnabled()
    {
        return false;
        //return KeyCredentialManager.IsSupportedAsync().GetResults();
    }

    public async Task<Result<bool>> SignInWithPasswordAsync(string password, CancellationToken cancellationToken = default)
    {
        var serialNumber = _settingService.SerialNumber;
        var Settings = await _mediator.Send(new GetEntityByKeyQuery<SettingsEntity>(
                new BaseRequestConfig<SettingsEntity>(
                    Where: _ => _.SerialNumber == serialNumber)), cancellationToken)
            .ConfigureAwait(false);

#if DEBUG
        var Authenticated = Result<bool>.Ok(true);
#else
        var Authenticated = Result<bool>.Ok(Settings is not null && HelperMethods.ValidateRfcDerivedEncrypt(password, Settings.HashedMainpassword));
#endif

        UpdateAuthenticationStatus(Authenticated.Value);
        return Authenticated;
    }

    public async Task<Result<bool>> SignInWithWindowsHelloAsync()
    {
        if (!await IsWindowsHelloEnabledAsync().ConfigureAwait(false))
        {
            return Result<bool>.Error("Windows Hello", $"فشل تسجيل الدخول باستخدام Windows Hello: Windows Hello is not enabled");
        }

        //var creationRequest = await KeyCredentialManager.OpenAsync(Environment.UserName);
        //if (creationRequest.Status != KeyCredentialStatus.Success)
        //{
        //    return Result<bool>.Error("Windows Hello", $"فشل تسجيل الدخول باستخدام Windows Hello: {creationRequest.Status}");
        //}

        //var challengeBuffer = CryptographicBuffer.DecodeFromBase64String("challange");
        //var signResult = await creationRequest.Credential.RequestSignAsync(challengeBuffer);
        //var Authenticated = Result<bool>.Ok(signResult.Status == KeyCredentialStatus.Success);
        var Authenticated = Result<bool>.Ok(false);

        UpdateAuthenticationStatus(Authenticated.Value);
        return Authenticated;
    }

    public void Logoff()
    {
        UpdateAuthenticationStatus(false);
    }

    private void UpdateAuthenticationStatus(bool isAuthenticated)
    {
        IsAuthenticated = isAuthenticated;
        _messenger.Send(new AuthencationUpdatedMessage(IsAuthenticated));
    }
}