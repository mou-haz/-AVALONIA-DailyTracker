using CommunityToolkit.Mvvm.Messaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Core.IocModules;
using DailyTracker.Core.IocModules.Helpers;
using DailyTracker.IocModules;
using DryIoc;
using DryIoc.Microsoft.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MinimalMediator.Helpers;
using Serilog;

namespace DailyTracker;

public partial class App : Avalonia.Application, IStartupControl
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public async override void OnFrameworkInitializationCompleted()
    {
        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

#if true
        const string serilogIOutputTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";
        var _host = new HostBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .UseServiceProviderFactory(new DryIocServiceProviderFactory())
            .ConfigureContainer<Container>(_ => _.SetupDailyTrackerCoreModule().SetupAvaloniaHead())
            .UseSerilog((_, loggerConfiguration) =>
            {
                loggerConfiguration
                    .Enrich.FromLogContext()
                    .WriteTo.Async(_ => _.Debug(
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate))
                    /*.WriteTo.Async(_ => _.File(
                        $"Logging.txt".GetFullPath(),
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        rollingInterval: RollingInterval.Day,
                        outputTemplate: serilogIOutputTemplate,
                        fileSizeLimitBytes: 10 * 1024 * 1024,
                        rollOnFileSizeLimit: true,
                        retainedFileCountLimit: 5))*/
                    //.WriteTo.AppCenter(Serilog.Events.LogEventLevel.Verbose)
                    .WriteTo.Async(_ => _.UseDbLogService(
                        WeakReferenceMessenger.Default,
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate,
                        maxDatabaseSizeinBytes: 15 * 1024 * 1024));
            })
            //.UseSerilog((_, loggerConfiguration) => loggerConfiguration
            //    .Enrich.FromLogContext()
            //    .WriteTo.Async(_ => _.Debug(
            //            restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
            //            outputTemplate: serilogIOutputTemplate)))
            .ConfigureAppConfiguration((_, configurationBuilder) => configurationBuilder.AddJsonFile("appsettings.json", optional: true))
            .ConfigureServices((_, services) => services.AddMinimalMediator(
                _ => true, true, ServiceLifetime.Singleton, [ExternalAssemblies.CoreModule, ExternalAssemblies.ApplicationLayer]))
            .Build();

        Ioc.Default.ConfigureServices(_host.Services);

        try
        {
            var _args = new DefaultActivationArguments(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime _desktop
                ? Json.ToObject<object>(_desktop.Args?.FirstOrDefault() ?? string.Empty)
                : null);

            var activationService = Ioc.Default.GetRequiredService<IActivationService>();
            await activationService.ActivateAsync(_args).ConfigureAwait(false);
        }
        catch (Exception e)
        {

        }

#else

LaunchDecoy();

#endif

        base.OnFrameworkInitializationCompleted();
    }

    private void LaunchDecoy()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new Window()
            {
                Content = new DecoyWindow()
            };
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new DecoyWindow();
        }
    }

    public static TopLevel GetTopLevel()
    {
        if (Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            return desktop.MainWindow!;
        }
        else if (Current?.ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            var _value = TopLevel.GetTopLevel(singleViewPlatform.MainView);
            return _value!;
        }

        return null;
    }

    ValueTask IStartupControl.PrepareForDisplay()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView();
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
        IClassicDesktopStyleApplicationLifetime desktop when desktop.MainWindow?.Content is MainView _mainView => _mainView,
        ISingleViewApplicationLifetime singleViewPlatform when singleViewPlatform.MainView is MainView mainView => mainView,
        _ => null,
    };
}
