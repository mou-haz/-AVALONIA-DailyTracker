using System.Runtime.InteropServices;
using Avalonia;
using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Base.Domain.Common.Extensions;
using DailyTracker.Core.IocModules;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.Core.Services.LogService;
using DailyTracker.IocModules;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MinimalMediator.Helpers;
using Serilog;
using SkiaSharp;

namespace DailyTracker;

public partial class App : Avalonia.Application, IStartupControl
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);

        LiveCharts.Configure(config =>
                config
                    .AddDarkTheme()
                    .HasGlobalSKTypeface(SKFontManager.Default.MatchCharacter('أ'))
        );
    }

    const string serilogIOutputTemplate =
        "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";

    public async override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

#if true

        PrepareAppHost(serilogIOutputTemplate);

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

#else

        LaunchDecoy();

#endif

        base.OnFrameworkInitializationCompleted();
    }

    private static IHost? _host;

    private static void PrepareAppHost(string serilogIOutputTemplate)
    {
        _host = new HostBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .UseServiceProviderFactory(new DryIocServiceProviderFactory())
            .ConfigureContainer<Container>(container => container.SetupDailyTrackerCoreModule().SetupAvaloniaHead())
            .UseSerilog((_, loggerConfiguration) =>
            {
                loggerConfiguration
                    .Enrich.FromLogContext()
                    .WriteTo.Debug(
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate);

                if (Design.IsDesignMode || OperatingSystem.IsBrowser())
                {
                    return;
                }

                var loggingPath = System.IO.Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "LoggingDb.db");

                loggerConfiguration.WriteTo.UseDbLogService(
                    WeakReferenceMessenger.Default,
                    restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                    logDbPath: loggingPath,
                    outputTemplate: serilogIOutputTemplate,
                    maxDatabaseSizeinBytes: 15 * 1024 * 1024);
            })
            .ConfigureAppConfiguration((_, configurationBuilder) =>
                configurationBuilder.AddJsonFile("appsettings.json", optional: true))
            .ConfigureServices((_, services) => services.AddMinimalMediator(
                _ => true, true, ServiceLifetime.Transient,
                [ExternalAssemblies.CoreModule, ExternalAssemblies.ApplicationLayer]))
            .Build();

        Ioc.Default.ConfigureServices(_host.Services);
    }

    private void LaunchDecoy()
    {
        PrepareAppHost(serilogIOutputTemplate);

        var content =
            new DecoyWindow();
        //     new TextBlock()
        // {
        //     Text = "Test Text"
        // };

        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
            {
                var mainWindow = new Window
                {
                    WindowState = WindowState.Maximized,
                    Content = content,
                };

                desktop.MainWindow = mainWindow;
#if DEBUG
                mainWindow.AttachDevTools();
#endif
                break;
            }

            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = content;
                break;
        }
    }

    public static TopLevel? GetTopLevel()
    {
        return Current?.ApplicationLifetime switch
        {
            IClassicDesktopStyleApplicationLifetime desktop => desktop.MainWindow!,
            ISingleViewApplicationLifetime singleViewPlatform => TopLevel.GetTopLevel(singleViewPlatform.MainView),
            _ => null
        };
    }

    ValueTask IStartupControl.PrepareForDisplay()
    {
        switch (ApplicationLifetime)
        {
            case IClassicDesktopStyleApplicationLifetime desktop:
                desktop.MainWindow = new MainWindow();
                break;
            case ISingleViewApplicationLifetime singleViewPlatform:
                singleViewPlatform.MainView = new MainView();
                break;
        }

        return ValueTask.CompletedTask;
    }

    ValueTask<object> IStartupControl.GetMainNavigationFrame()
    {
        var _result = GetMainView()?.GetMainFrame;

        return _result is null
            ? throw new NotImplementedException("app can't start if no frame can be obtained")
            : ValueTask.FromResult<object>(_result);
    }

    ValueTask IStartupControl.Activate()
    {
        //TODO: check titlebar implementaion
        //_ = GetMainView()?.GetTitleBar;
        //_titleBar.WrapWindowAsTitlebar(null);

        return ValueTask.CompletedTask;
    }

    private MainView? GetMainView() => ApplicationLifetime switch
    {
        IClassicDesktopStyleApplicationLifetime { MainWindow: MainWindow mainWindow } => mainWindow.GetMainView(),
        ISingleViewApplicationLifetime { MainView: MainView mainView } => mainView,
        _ => null,
    };
}