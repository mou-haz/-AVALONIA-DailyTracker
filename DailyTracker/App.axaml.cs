using Avalonia;
using Avalonia.Media;
using Avalonia.Platform;
using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Services.Activation;
using DailyTracker.Application.Services.SettingService;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Core.IocModules;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Core.Services.LogService;
using DailyTracker.IocModules;
using DailyTracker.MVVM.IocHelpers;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using NetTopologySuite.Utilities;
using Serilog;
using SkiaSharp;

namespace DailyTracker;

public partial class App : Avalonia.Application, IStartupControl
{
    public static Action<App>? AfterSetup { get; set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        //NEEDED FOR ANDROID (native typefaces are monolinguals?!), use it for all for consistency.
        using var cairoFontData = SKData.Create(AssetLoader.Open(new Uri("avares://DailyTracker/Assets/Fonts/Cairo.ttf")));

        LiveCharts.Configure(config =>
            config
                .AddDarkTheme()
                .HasGlobalSKTypeface(SKTypeface.FromData(cairoFontData))
                .UseRightToLeftSettings());
    }

    private const string SerilogIOutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";

    public async override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

        PrepareAppHost(SerilogIOutputTemplate);

        try
        {
            var _args = new DefaultActivationArguments(
                ApplicationLifetime is IClassicDesktopStyleApplicationLifetime _desktop
                    ? Json.ToObject<object>(_desktop.Args?.FirstOrDefault() ?? string.Empty)
                    : null);

            var activationService = Ioc.Default.GetRequiredService<IActivationService>();
            await activationService.ActivateAsync(_args).ConfigureAwait(false);
        }
        catch (Exception e)
        {
            Debug.WriteLine($"[APP] :: {e.GetExceptionDescription()}");
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static IHost? _host;

    public static Action<IContainer>? SetupContainer { get; set; }

    private void PrepareAppHost(string serilogIOutputTemplate)
    {
        var container =
            new Container(DryIocAdapter.MicrosoftDependencyInjectionRules
                    .WithoutThrowIfDependencyHasShorterReuseLifespan())
                .SetupDailyTrackerCoreModuleWithMediator(Reuse.Transient)
                .SetupDailyTrackerMvvmModule()
                .SetupAvaloniaHead();

        SetupContainer?.Invoke(container);

        _host = new HostBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .UseServiceProviderFactory(new DryIocServiceProviderFactory(container))
            .UseSerilog((_, loggerConfiguration) =>
            {
                var logDbPath =
                    DefaultLocalSettingsService.GetFullPathForFileInDataFolder("LoggingDb.db");

#if WINDOWS8_0_OR_GREATER
                if (RuntimeHelper.IsMSIX)
                {
                    logDbPath = Infrastructure.Services.SettingsService.PackagedLocalSettingsService.Instance
                        .GetFullPathForFileInPersistanceDataFolder("Logging.db");

                    loggerConfiguration
                        .WriteTo.File(
                            Infrastructure.Services.SettingsService.PackagedLocalSettingsService.Instance
                                .GetFullPathForFileInPersistanceDataFolder("Logging.txt"),
                            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                            rollingInterval: RollingInterval.Day,
                            outputTemplate: serilogIOutputTemplate,
                            fileSizeLimitBytes: 10 * 1024 * 1024,
                            rollOnFileSizeLimit: true,
                            retainedFileCountLimit: 5);
                }
#endif
                loggerConfiguration
                    .Enrich.FromLogContext()
                    .WriteTo.Debug(
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate);

                if (Design.IsDesignMode || OperatingSystem.IsBrowser())
                {
                    return;
                }

                loggerConfiguration
                    .WriteTo.UseDbLogService(
                        WeakReferenceMessenger.Default,
                        logDbPath,
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate,
                        maxDatabaseSizeInBytes: 15 * 1024 * 1024);
            })
            .ConfigureAppConfiguration(configurationBuilder => configurationBuilder
                .AddUserSecrets<App>()
                .AddUserSecrets(ExternalAssemblies.CoreModule)
                .AddJsonFile("appsettings.json", optional: true))
            .Build();

        Ioc.Default.ConfigureServices(_host.Services);

        var config = Ioc.Default.GetService<IConfiguration>();
        var t = config.GetSection("googleDrive")["clientId"];
    }

    public static TopLevel? GetTopLevel() => Current?.ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow!,
        ISingleViewApplicationLifetime singleViewPlatform => TopLevel.GetTopLevel(singleViewPlatform.MainView),
        _ => null
    };

    ValueTask IStartupControl.PrepareForDisplay()
    {
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindow();
#if DEBUG
                //desktop.MainWindow.AttachDevTools();
#endif
                break;
            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = new MainView();
                break;
        }

        return ValueTask.CompletedTask;
    }

    ValueTask<object> IStartupControl.GetMainNavigationFrame() => GetMainView()?.GetMainFrame is { } frame
        ? ValueTask.FromResult<object>(frame)
        : throw new NotImplementedException("app can't start if no frame can be obtained");

    ValueTask IStartupControl.Activate()
    {
        AfterSetup?.Invoke(this);
        return ValueTask.CompletedTask;
    }

    private MainView? GetMainView() => ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime { MainWindow: MainWindow mainWindow } => mainWindow.GetMainView(),
        ISingleViewApplicationLifetime { MainView: MainView mainView } => mainView,
        _ => null,
    };
}