using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Labs.Controls;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.VisualTree;
using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Services.Activation;
using DailyTracker.Application.Services.SettingService;
using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;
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
    public static TopLevel? TopLevel { get; private set; }

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        //NEEDED FOR ANDROID (native typefaces are monolinguals?!), use it for all for consistency.
        using var cairoFontData =
            SKData.Create(AssetLoader.Open(new Uri("avares://DailyTracker/Assets/Fonts/Cairo.ttf")));

        LiveCharts.Configure(config =>
            config
                .AddDarkTheme()
                .HasTextSettings(new TextSettings() { DefaultTypeface = SKTypeface.FromData(cairoFontData) })
                .UseRightToLeftSettings());
    }

    private const string SerilogIOutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";

    public async override void OnFrameworkInitializationCompleted()
    {
        PrepareAppHost(SerilogIOutputTemplate);
        base.OnFrameworkInitializationCompleted();
    }

    private static IHost? _host;

    public static Action<IContainer>? SetupContainer { get; set; }

    private void PrepareAppHost(string serilogIOutputTemplate)
    {
        var container =
            new Container(Rules.MicrosoftDependencyInjectionRules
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

        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                var mainWindow = new MainWindow();
                UpdateMainView(mainWindow.GetMainView());
                desktop.MainWindow = mainWindow;
                break;
            case IActivityApplicationLifetime activityLifetime:
                activityLifetime.MainViewFactory = CreateRootView;
                break;
            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = CreateRootView();
                break;
        }
    }

    private Control CreateRootView() => UpdateMainView(new MainView());

    ValueTask IStartupControl.PrepareForDisplay() => ValueTask.CompletedTask;

    private MainView? _mainView;
    private MainView UpdateMainView(MainView mainView)
    {
        _mainView?.Loaded -= OnMainViewLoaded;

        _mainView = mainView;
        _mainView.Loaded += OnMainViewLoaded;
        return _mainView;
    }

    private async void OnMainViewLoaded(object? sender, RoutedEventArgs e)
    {
        try
        {
            TopLevel = TopLevel.GetTopLevel(_mainView);

            var _args = new DefaultActivationArguments(
                ApplicationLifetime is IClassicDesktopStyleApplicationLifetime _desktop
                    ? Json.ToObject<object>(_desktop.Args?.FirstOrDefault() ?? string.Empty)
                    : null);

            var activationService = Ioc.Default.GetRequiredService<IActivationService>();
            await activationService.ActivateAsync(_args).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[APP] :: {ex.GetExceptionDescription()}");
        }
        finally
        {
            _mainView?.Loaded -= OnMainViewLoaded;
        }
    }

    ValueTask<object> IStartupControl.GetMainNavigationFrame() => _mainView?.GetMainFrame is { } frame
            ? ValueTask.FromResult<object>(frame)
            : throw new NotImplementedException("app can't start if no frame can be obtained");

    ValueTask IStartupControl.Activate()
    {
        AfterSetup?.Invoke(this);
        return ValueTask.CompletedTask;
    }
}