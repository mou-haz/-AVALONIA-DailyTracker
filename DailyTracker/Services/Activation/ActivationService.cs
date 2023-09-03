using Avalonia.Threading;
using Microsoft.Extensions.Configuration;
using Serilog;

namespace DailyTracker.Infrastructure.Services.Activation;

internal interface IStartupControl
{
    Task PrepareForDisplay();
    object GetMainNavigationFrame();
    Task Activate();
}

internal sealed class ActivationService : IActivationService
{
    private readonly ActivationHandler<DefaultActivationArguments> _defaultHandler;
    private readonly IEnumerable<IActivationHandler> _activationHandlers;

    //private readonly IThemeSelectorService _themeSelectorService;
    private readonly IDispatcherService _dispatcherService;
    private readonly IDialogService _dialogService;
    private readonly INavigationService _navigationService;
    private readonly ILocalizationService _localiztionService;
    private readonly ILocalSettingsService _localSettingsService;
    private readonly IDataStorage _dataStorage;
    private readonly ILogStorage _logStorage;
    private readonly ILogger _logService;

    private readonly IStartupControl _startupControl;
    private bool _cancelling = false;

    public ActivationService(ActivationHandler<DefaultActivationArguments> defaultHandler, IEnumerable<IActivationHandler> activationHandlers,/* IThemeSelectorService themeSelectorService,*/ IStartupControl startupControl,IDialogService dialogService, IDispatcherService dispatcherService, INavigationService navigationService, ILocalizationService localiztionService, ILocalSettingsService localSettingsService, IDataStorage dataStorage, ILogStorage logStorage, ILogger logService)
    {
        _defaultHandler = defaultHandler;
        _activationHandlers = activationHandlers;
        //_themeSelectorService = themeSelectorService;
        _startupControl = startupControl;
        _dialogService = dialogService;
        _dispatcherService = dispatcherService;
        _navigationService = navigationService;
        _localiztionService = localiztionService;
        _localSettingsService = localSettingsService;
        _dataStorage = dataStorage;
        _logStorage = logStorage;
        _logService = logService;
    }

    public async Task ActivateAsync(object activationArgs)
    {
        // Prepare the Startup Control.
        await PrepareStartupControl().ConfigureAwait(false);
        
        // Execute tasks before activation.
        await InitializeAsync().ConfigureAwait(false);

        // Activate Startup Control
        await _startupControl.Activate().ConfigureAwait(false);

        // Handle activation via ActivationHandlers.
        await HandleActivationAsync(activationArgs).ConfigureAwait(false);

        // Execute tasks after activation.
        await StartupAsync().ConfigureAwait(false);
    }

    private async Task PrepareStartupControl()
    {
        await _startupControl.PrepareForDisplay().ConfigureAwait(false);
    }

    //TODO: OnExitAddHandler
    //private void OnCloseHandler(object sender, WindowEventArgs args)
    //{
    //    args.Handled = true;

    //    if (_cancelling)
    //    {
    //        return;
    //    }

    //    _cancelling = true;

    //    // using showasync without commands, just exits app, unless u don't await it (u need to await the result of the task)
    //    var okCommand = new RelayCommand(() => { Environment.Exit(0); _cancelling = false; });
    //    var cancelCommand = new RelayCommand(() => { _cancelling = false; });

    //    _dialogService.ShowAsync("تحذير", "سيتم الخروج من البرنامج !", "موافق", okCommand, "إلغاء", cancelCommand);
    //}

    private async Task HandleActivationAsync(object activationArgs)
    {
        var activationHandler = _activationHandlers.FirstOrDefault(handler => handler.CanHandle(activationArgs));

        if (activationHandler is not null)
        {
            await activationHandler.HandleAsync(activationArgs).ConfigureAwait(false);
        }

        if (_defaultHandler.CanHandle(activationArgs))
        {
            await _defaultHandler.HandleAsync(activationArgs).ConfigureAwait(false);
        }
    }

    private async Task InitializeAsync()
    {
        IConfiguration config = new ConfigurationBuilder()
            .AddUserSecrets<App>()
            .Build();

        //        var SyncfusionKey = config.GetSection("syncfusion")["SyncfusionKey"];
        //        Syncfusion.Licensing.SyncfusionLicenseProvider.RegisterLicense(SyncfusionKey);

#if DEBUG
        var MicrosoftAnalyticsKey = config.GetSection("microsoft")["MicrosoftAnalyticsKey-DEBUG"];
#else
        var MicrosoftAnalyticsKey = config.GetSection("microsoft")["MicrosoftAnalyticsKey"];
#endif

        //AppCenter.Start(MicrosoftAnalyticsKey, typeof(Analytics), typeof(Crashes));
        //Analytics.TrackEvent("AppStarted");

        var dbVerified = await VerifyDb().ConfigureAwait(false);

        if (!dbVerified)
        {
            throw new Exception("CAN'T START APP DB CAN'T BE CREATED");
        }

        //TODO: Check Any initilization needed
        _dialogService.Initialize(() => Dispatcher.UIThread.Invoke(App.GetTopLevel));
        _navigationService.Initialize(_startupControl.GetMainNavigationFrame());

        _logService.Information(@$"App started by user at : {DateTime.Now:f}");
    }

    private async Task<bool> VerifyDb()
    {
        return await _logStorage.VerifyDb().ConfigureAwait(false)
               && await _dataStorage.VerifyDb().ConfigureAwait(false);
    }

    private async Task StartupAsync()
    {
        await Task.CompletedTask;
    }
}