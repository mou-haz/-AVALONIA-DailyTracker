using Autofac.Extensions.DependencyInjection;
using DailyTracker.Infrastructure.AutofacModules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using SByteDev.Serilog.Sinks.AppCenter;
using Serilog;

namespace DailyTracker;

public partial class App : Avalonia.Application, IStartupControl
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override async void OnFrameworkInitializationCompleted()
    {

        // Line below is needed to remove Avalonia data validation.
        // Without this line you will get duplicate validations from both Avalonia and CT
        BindingPlugins.DataValidators.RemoveAt(0);

        var _host = new HostBuilder()
            .UseContentRoot(AppContext.BaseDirectory)
            .UseServiceProviderFactory(new AutofacServiceProviderFactory(containerBuilder =>
            {
                containerBuilder
                    .RegisterModule<ActivationModule>()
                    .RegisterModule<NavigationModule>()
                    .RegisterModule<ServicesModule>()
                    .RegisterModule<DatabaseModule>()
                    .RegisterModule<MediatorModule>();
            }))
            .UseSerilog((hostBuilderContext, loggerConfiguration) =>
            {
                var serilogIOutputTemplate = "[{Timestamp:HH:mm:ss} {Level:u3}] [{Context}] {Message:lj}{NewLine}{Exception}";

                loggerConfiguration
                    .Enrich.FromLogContext()
                    /*.WriteTo.Async(_ => _.Debug(
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate))
                    .WriteTo.Async(_ => _.File(
                        $"Logging.txt".GetFullPath(),
                        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
                        rollingInterval: RollingInterval.Day,
                        outputTemplate: serilogIOutputTemplate,
                        fileSizeLimitBytes: 10 * 1024 * 1024,
                        rollOnFileSizeLimit: true,
                        retainedFileCountLimit: 5))
                    //.WriteTo.AppCenter(Serilog.Events.LogEventLevel.Verbose)
                    .WriteTo.Async(_ => _.UseDbLogService(
                        Serilog.Events.LogEventLevel.Information,
                        outputTemplate: serilogIOutputTemplate))*/;
            })
            .ConfigureAppConfiguration((hostBuilderContext, configurationBuilder) =>
            {
                configurationBuilder
                    .AddJsonFile("appsettings.json", optional: true)
                    .AddJsonFile($"appsettings.{hostBuilderContext.HostingEnvironment.EnvironmentName}.json", optional: true)
                    .AddEnvironmentVariables();
            })
            .Build();

        Ioc.Default.ConfigureServices(_host.Services);

        base.OnFrameworkInitializationCompleted();

        var _args = new DefaultActivationArguments(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime _desktop 
            ? _desktop.Args 
            : null);

        //await PrepareForDisplay().ConfigureAwait(false);
        var activationService = Ioc.Default.GetRequiredService<IActivationService>();
        await activationService.ActivateAsync(_args).ConfigureAwait(false);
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

    Task IStartupControl.PrepareForDisplay()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow();
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            singleViewPlatform.MainView = new MainView();
        }

        return Task.CompletedTask;
    }

    object IStartupControl.GetMainNavigationFrame()
    {
        var _result = GetMainView().GetMainFrame;

        return _result is null 
            ? throw new NotImplementedException("app can't start if no frame can be obtained") 
            : _result;
    }

    Task IStartupControl.Activate()
    {
        //TODO: check titlebar implementaion
        var _titleBar = GetMainView().GetTitleBar;
        _titleBar.WrapWindowAsTitlebar(null);

        return Task.CompletedTask;
    }

    private MainView GetMainView()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            if (desktop.MainWindow.Content is MainView _mainView)
            {
                return _mainView;
            }
        }
        else if (ApplicationLifetime is ISingleViewApplicationLifetime singleViewPlatform)
        {
            if (singleViewPlatform.MainView is MainView _mainView)
            {
                return _mainView;
            }
        }
        return null;
    }
}
