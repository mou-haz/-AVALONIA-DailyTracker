using DailyTracker.Application.ViewModels;

namespace DailyTracker.Application.Services;

public sealed class DefaultActivationHandler : ActivationHandler<DefaultActivationArguments>
{
    private readonly INavigationService _navigationService;
    private readonly ILocalSettingsService _settingsService;
    private readonly IMediator _mediator;
    private readonly IDispatcherService _dispatcherService;

    public DefaultActivationHandler(INavigationService navigationService, IMediator mediator, ILocalSettingsService settingsService, IDispatcherService dispatcherService)
    {
        _navigationService = navigationService;
        _mediator = mediator;
        _settingsService = settingsService;
        _dispatcherService = dispatcherService;
    }

    protected override bool CanHandleInternal(DefaultActivationArguments args)
    {
        return _navigationService.CanNavigate;
    }

    protected async override Task HandleInternalAsync(DefaultActivationArguments args)
    {
        var _args = await _dispatcherService.InvokeAsync(() => args.Arguments);
        var shellArgs = new ShellArgs(typeof(DashboardViewModel), _args);
        
        await CheckIfUserIsInitialized().ConfigureAwait(false);

        if (await _settingsService.ReadSettingAsync(nameof(ILocalSettingsService.Initiated), false).ConfigureAwait(false))
        {
            await _dispatcherService.InvokeAsync(() => _navigationService.Navigate(typeof(LoginViewModel), shellArgs))
                .ConfigureAwait(false);
        }
        else
        {
            await _dispatcherService.InvokeAsync(() => _navigationService.Navigate(typeof(WelcomeViewModel), shellArgs))
                .ConfigureAwait(false);
        }

        await _dispatcherService.InvokeAsync(() => _navigationService.ClearNavigationHistory())
            .ConfigureAwait(false);
    }

    private async Task CheckIfUserIsInitialized()
    {
        var usersCount = await _mediator.Send(new GetEntitiesCountQuery<SettingsEntity>(new BaseRequestConfig<SettingsEntity>()))
            .ConfigureAwait(false);

        await _settingsService.SaveSettingAsync(nameof(ILocalSettingsService.Initiated), usersCount != 0)
            .ConfigureAwait(false);
    }
}